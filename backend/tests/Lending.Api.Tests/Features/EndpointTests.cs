using System.Net;
using System.Text.Json;
using CsCheck;
using Lending.Api.Features.Catalog;
using Lending.Api.Features.Loans;
using Lending.Api.Features.Maintenance;
using Lending.Api.Features.Members;
using Lending.Api.Features.Reservations;
using Lending.Domain.Catalog;

namespace Lending.Api.Tests.Features;

public sealed class EndpointTests(LendingApp app) : IClassFixture<LendingApp>
{
    /// <summary>一様に選ぶとほとんど出ない、制御文字や絵文字の半分、全角の空白を多めに混ぜる。</summary>
    private static readonly Gen<string> Texts = Gen.Frequency(
        (4, Gen.Char['a', 'z']), (2, Gen.Char), (1, Gen.Char['\0', '\x1f']), (1, Gen.OneOf('　', '\ud83d', '\ude00', '"', '\'')))
        .Array[0, 110].Select(letters => new string(letters));

    private async Task<EquipmentResponse> RegisterEquipment()
    {
        var category = await app.Post<CategoryResponse>("/categories", new { name = "映像機器" });
        return await app.Post<EquipmentResponse>("/equipment", new { name = "カメラ", categoryId = category.Id });
    }

    private Task<MemberResponse> RegisterMember() => app.Post<MemberResponse>("/members", new { name = "佐藤" });

    [Fact]
    public async Task 同じ備品を同時に借りても1人しか借りられない()
    {
        var camera = await RegisterEquipment();
        var members = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => RegisterMember()));
        var results = await Task.WhenAll(members.Select(member =>
            app.StatusOfPost("/loans", new { equipmentId = camera.Id, memberId = member.Id })));
        Assert.Equal(1, results.Count(status => status == HttpStatusCode.Created));
        Assert.Equal(7, results.Count(status => status == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task 別々の備品を同時に借りても上限を超えない()
    {
        var member = await RegisterMember();
        var cameras = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => RegisterEquipment()));
        var results = await Task.WhenAll(cameras.Select(camera =>
            app.StatusOfPost("/loans", new { equipmentId = camera.Id, memberId = member.Id })));
        Assert.Equal(3, results.Count(status => status == HttpStatusCode.Created));
    }

    [Fact]
    public async Task 貸出と修理を同時に始めても片方しか通らない()
    {
        var camera = await RegisterEquipment();
        var member = await RegisterMember();
        var results = await Task.WhenAll(
            app.StatusOfPost("/loans", new { equipmentId = camera.Id, memberId = member.Id }),
            app.StatusOfPost("/repairs", new { equipmentId = camera.Id, symptom = "映らない" }));
        Assert.Equal([HttpStatusCode.Created, HttpStatusCode.Conflict], results.Order());
    }

    [Fact]
    public async Task 存在しない相手は404で読めない入力は400()
    {
        var nobody = Guid.NewGuid();
        var camera = await RegisterEquipment();
        Assert.Equal(HttpStatusCode.NotFound, await app.StatusOfPost("/equipment", new { name = "x", categoryId = nobody }));
        Assert.Equal(HttpStatusCode.NotFound, await app.StatusOfPost("/loans", new { equipmentId = camera.Id, memberId = nobody }));
        Assert.Equal(HttpStatusCode.NotFound, await app.StatusOfPost("/reservations", new { equipmentId = nobody, memberId = nobody }));
        Assert.Equal(HttpStatusCode.NotFound, await app.StatusOfPost("/repairs", new { equipmentId = nobody, symptom = "x" }));
        Assert.Equal(HttpStatusCode.NotFound, await app.StatusOfPost($"/loans/{nobody}/return"));
        Assert.Equal(HttpStatusCode.NotFound, await app.StatusOfPost($"/loans/{nobody}/extension"));
        Assert.Equal(HttpStatusCode.NotFound, await app.StatusOfPost($"/reservations/{nobody}/cancellation"));
        Assert.Equal(HttpStatusCode.NotFound, await app.StatusOfPost($"/repairs/{nobody}/completion"));
        Assert.Equal(HttpStatusCode.BadRequest, await app.StatusOfPost("/members", new { name = (string?)null }));
    }

    [Fact]
    public async Task 延長は同時に申し出ても1回分しか延びない()
    {
        var camera = await RegisterEquipment();
        var member = await RegisterMember();
        var loan = await app.Post<LoanResponse>("/loans", new { equipmentId = camera.Id, memberId = member.Id });
        var results = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ =>
            app.StatusOfPost($"/loans/{loan.Id}/extension")));
        Assert.Equal(1, results.Count(status => status == HttpStatusCode.OK));
    }

    [Fact]
    public async Task 期限切れの備品を返すまでほかの備品も借りられない()
    {
        var member = await RegisterMember();
        var (late, wanted) = (await RegisterEquipment(), await RegisterEquipment());
        app.TodayIs(new DateOnly(2026, 4, 1));
        var loan = await app.Post<LoanResponse>("/loans", new { equipmentId = late.Id, memberId = member.Id });

        app.TodayIs(new DateOnly(2026, 4, 16));
        await app.PostRejected("/loans", new { equipmentId = wanted.Id, memberId = member.Id });

        await app.Post<LoanResponse>($"/loans/{loan.Id}/return");
        await app.Post<LoanResponse>("/loans", new { equipmentId = wanted.Id, memberId = member.Id });
    }

    [Fact]
    public async Task 先頭の人が予約を取り消すと次の人に順番が回る()
    {
        var camera = await RegisterEquipment();
        var (borrower, first, second) = (await RegisterMember(), await RegisterMember(), await RegisterMember());
        app.TodayIs(new DateOnly(2026, 4, 1));
        var loan = await app.Post<LoanResponse>("/loans", new { equipmentId = camera.Id, memberId = borrower.Id });
        var head = await app.Post<ReservationResponse>("/reservations", new { equipmentId = camera.Id, memberId = first.Id });
        app.TodayIs(new DateOnly(2026, 4, 2));
        var next = await app.Post<ReservationResponse>("/reservations", new { equipmentId = camera.Id, memberId = second.Id });
        await app.Post<LoanResponse>($"/loans/{loan.Id}/return");

        var queue = (await app.Get<ReservationResponse[]>("/reservations")).Select(row => row.Id).ToArray();
        Assert.True(Array.IndexOf(queue, head.Id) < Array.IndexOf(queue, next.Id));
        await app.PostRejected("/loans", new { equipmentId = camera.Id, memberId = second.Id });

        Assert.Equal(HttpStatusCode.NoContent, await app.StatusOfPost($"/reservations/{head.Id}/cancellation"));
        Assert.Equal(HttpStatusCode.Conflict, await app.StatusOfPost($"/reservations/{head.Id}/cancellation"));
        await app.Post<LoanResponse>("/loans", new { equipmentId = camera.Id, memberId = second.Id });
    }

    [Fact]
    public async Task 修理を終えると一覧から消えて借りられるようになる()
    {
        var camera = await RegisterEquipment();
        var repair = await app.Post<RepairResponse>("/repairs", new { equipmentId = camera.Id, symptom = "映らない" });
        Assert.Contains(await app.Get<RepairResponse[]>("/repairs"), row => row.Id == repair.Id);
        Assert.Equal(EquipmentAvailability.UnderRepair, await AvailabilityOf(camera.Id));

        Assert.Equal(HttpStatusCode.NoContent, await app.StatusOfPost($"/repairs/{repair.Id}/completion"));
        Assert.DoesNotContain(await app.Get<RepairResponse[]>("/repairs"), row => row.Id == repair.Id);
        Assert.Equal(EquipmentAvailability.Available, await AvailabilityOf(camera.Id));
    }

    [Fact]
    public async Task 同じ予約と返却を同時に送っても1回だけ受け付ける()
    {
        var camera = await RegisterEquipment();
        var (borrower, waiter) = (await RegisterMember(), await RegisterMember());
        var loan = await app.Post<LoanResponse>("/loans", new { equipmentId = camera.Id, memberId = borrower.Id });

        var reserved = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ =>
            app.StatusOfPost("/reservations", new { equipmentId = camera.Id, memberId = waiter.Id })));
        Assert.Equal(1, reserved.Count(status => status == HttpStatusCode.Created));
        Assert.Equal(3, reserved.Count(status => status == HttpStatusCode.Conflict));

        var returned = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => app.StatusOfPost($"/loans/{loan.Id}/return")));
        Assert.Equal(1, returned.Count(status => status == HttpStatusCode.OK));
        Assert.Equal(3, returned.Count(status => status == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task 一覧は急ぐものや古いものから並ぶ()
    {
        var member = await RegisterMember();
        var (first, second) = (await RegisterEquipment(), await RegisterEquipment());
        app.TodayIs(new DateOnly(2026, 4, 1));
        var early = await app.Post<LoanResponse>("/loans", new { equipmentId = first.Id, memberId = member.Id });
        app.TodayIs(new DateOnly(2026, 4, 2));
        var later = await app.Post<LoanResponse>("/loans", new { equipmentId = second.Id, memberId = member.Id });
        AssertOrder(early.Id, later.Id, (await app.Get<LoanResponse[]>("/loans")).Select(row => row.Id));

        var (broken, newer) = (await RegisterEquipment(), await RegisterEquipment());
        app.TodayIs(new DateOnly(2026, 4, 1));
        var old = await app.Post<RepairResponse>("/repairs", new { equipmentId = broken.Id, symptom = "映らない" });
        app.TodayIs(new DateOnly(2026, 4, 2));
        var recent = await app.Post<RepairResponse>("/repairs", new { equipmentId = newer.Id, symptom = "映らない" });
        AssertOrder(old.Id, recent.Id, (await app.Get<RepairResponse[]>("/repairs")).Select(row => row.Id));
    }

    [Fact]
    public async Task 状態は番号ではなく名前で返す()
    {
        var camera = await RegisterEquipment();
        Assert.Equal(EquipmentAvailability.Available, camera.Availability);
        var rows = await app.Get<JsonElement[]>("/equipment");
        var row = rows.Single(item => item.GetProperty("id").GetGuid() == camera.Id);
        Assert.Equal("Available", row.GetProperty("availability").GetString());
    }

    private static void AssertOrder(Guid first, Guid second, IEnumerable<Guid> rows) =>
        Assert.Equal([first, second], rows.Where(id => id == first || id == second));

    [Fact]
    public async Task 登録した物と人は名前順に並ぶ()
    {
        foreach (var name in new[] { "sort-b", "sort-a" })
        {
            var category = await app.Post<CategoryResponse>("/categories", new { name });
            await app.Post<EquipmentResponse>("/equipment", new { name, categoryId = category.Id });
            await app.Post<MemberResponse>("/members", new { name });
        }

        string[] expected = ["sort-a", "sort-b"];
        Assert.Equal(expected, (await app.Get<CategoryResponse[]>("/categories")).Select(row => row.Name).Where(IsSortSample));
        Assert.Equal(expected, (await app.Get<EquipmentResponse[]>("/equipment")).Select(row => row.Name).Where(IsSortSample));
        Assert.Equal(expected, (await app.Get<MemberResponse[]>("/members")).Select(row => row.Name).Where(IsSortSample));
    }

    [Fact]
    public async Task 空の名前は理由を添えて断る()
    {
        Assert.Equal("利用者名を入力してください。", await app.PostRejected("/members", new { name = "  " }));
        Assert.Equal("分類名を入力してください。", await app.PostRejected("/categories", new { name = "" }));
    }

    [Fact]
    public Task どんな文字列を送っても不具合にならない() => Texts.SampleAsync(async text =>
    {
        HttpStatusCode[] results =
        [
            await app.StatusOfPost("/members", new { name = text }),
            await app.StatusOfPost("/categories", new { name = text }),
        ];
        Assert.All(results, status => Assert.Contains(status, new[] { HttpStatusCode.Created, HttpStatusCode.Conflict }));
    }, iter: 200, threads: 1);

    private static bool IsSortSample(string name) => name.StartsWith("sort-", StringComparison.Ordinal);

    private async Task<EquipmentAvailability> AvailabilityOf(Guid id) =>
        (await app.Get<EquipmentResponse[]>("/equipment")).Single(row => row.Id == id).Availability;
}
