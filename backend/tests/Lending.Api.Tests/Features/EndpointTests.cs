using System.Net;
using Lending.Api.Features.Catalog;
using Lending.Api.Features.Loans;
using Lending.Api.Features.Members;

namespace Lending.Api.Tests.Features;

public sealed class EndpointTests(LendingApp app) : IClassFixture<LendingApp>
{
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
}
