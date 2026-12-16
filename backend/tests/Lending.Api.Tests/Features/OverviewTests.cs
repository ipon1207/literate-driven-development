using System.Net;
using Lending.Api.Features.Catalog;
using Lending.Api.Features.Dashboard.GetOverview;
using Lending.Api.Features.Loans;
using Lending.Api.Features.Maintenance;
using Lending.Api.Features.Members;
using Lending.Api.Features.Reservations;

namespace Lending.Api.Tests.Features;

/// <summary>全件を数えるので、ほかのテストと DB を分ける。</summary>
public sealed class OverviewTests(LendingApp app) : IClassFixture<LendingApp>
{
    [Fact]
    public async Task 終わった記録は数えない()
    {
        app.TodayIs(new DateOnly(2026, 4, 1));
        var category = await app.Post<CategoryResponse>("/categories", new { name = "映像機器" });
        async Task<EquipmentResponse> Register(string name) =>
            await app.Post<EquipmentResponse>("/equipment", new { name, categoryId = category.Id });
        var camera = await Register("カメラ");
        var monitor = await Register("モニター");
        var microphone = await Register("マイク");
        var sato = await app.Post<MemberResponse>("/members", new { name = "佐藤" });
        var suzuki = await app.Post<MemberResponse>("/members", new { name = "鈴木" });

        var late = await app.Post<LoanResponse>("/loans", new { equipmentId = camera.Id, memberId = sato.Id });
        var waiting = await app.Post<ReservationResponse>("/reservations", new { equipmentId = camera.Id, memberId = suzuki.Id });
        var repair = await app.Post<RepairResponse>("/repairs", new { equipmentId = microphone.Id, symptom = "音が出ない" });
        app.TodayIs(new DateOnly(2026, 4, 16));
        await app.Post<LoanResponse>("/loans", new { equipmentId = monitor.Id, memberId = suzuki.Id });

        var overview = await app.Get<OverviewResponse>("/overview");
        Assert.Equal((3, 2, 1, 1, 1), Counts(overview));

        await app.Post<LoanResponse>($"/loans/{late.Id}/return");
        Assert.Equal(HttpStatusCode.NoContent, await app.StatusOfPost($"/reservations/{waiting.Id}/cancellation"));
        Assert.Equal(HttpStatusCode.NoContent, await app.StatusOfPost($"/repairs/{repair.Id}/completion"));

        overview = await app.Get<OverviewResponse>("/overview");
        Assert.Equal((3, 1, 0, 0, 0), Counts(overview));
    }

    private static (int, int, int, int, int) Counts(OverviewResponse overview) =>
        (overview.Equipment, overview.OnLoan, overview.Overdue, overview.Waiting, overview.UnderRepair);
}
