using System.Net;
using Lending.Api.Features.Catalog;
using Lending.Api.Features.Loans;
using Lending.Api.Features.Maintenance;
using Lending.Api.Features.Members;
using Lending.Api.Features.Reservations;
using Lending.Domain.Catalog;

namespace Lending.Api.Tests.Stories;

/// <summary>順番を待って借りる</summary>
public sealed class WaitForTurnStory(LendingApp app) : IClassFixture<LendingApp>
{
    [Fact]
    public async Task 順番を待って借りる()
    {
        #region Story
        // 借りたい備品が、いつも空いているとは限らない。
        // 貸出、予約、修理という3つの業務が、1台のカメラをめぐってどう関わり合うかを追う。

        // ## カメラはもう貸し出されている
        //
        // 4月1日、佐藤さんがカメラを借りた。
        app.TodayIs(new DateOnly(2026, 4, 1));
        var category = await app.Post<CategoryResponse>("/categories", new { name = "撮影機材" });
        var camera = await app.Post<EquipmentResponse>("/equipment", new { name = "カメラ", categoryId = category.Id });
        var sato = await app.Post<MemberResponse>("/members", new { name = "佐藤" });
        var suzuki = await app.Post<MemberResponse>("/members", new { name = "鈴木" });
        var tanaka = await app.Post<MemberResponse>("/members", new { name = "田中" });
        // 借りる前は誰でも借りられたので、予約は受け付けない。
        var reason = await app.PostRejected("/reservations", new { equipmentId = camera.Id, memberId = suzuki.Id });
        Assert.Equal("この備品は今すぐ借りられます。", reason);

        var loan = await app.Post<LoanResponse>("/loans", new { equipmentId = camera.Id, memberId = sato.Id });
        // 理由: Reservation.Reserve

        // ## 鈴木さんが待つ
        //
        // 貸し出された後なら予約できる。鈴木さんが順番待ちに加わる。
        Assert.True(loan.CanExtend);
        await app.Post<ReservationResponse>("/reservations", new { equipmentId = camera.Id, memberId = suzuki.Id });
        // この瞬間、佐藤さんの貸出には誰も触れていないのに、延長できなくなる。
        loan = Assert.Single(await app.Get<LoanResponse[]>("/loans"));
        Assert.False(loan.CanExtend);
        reason = await app.PostRejected($"/loans/{loan.Id}/extension");
        Assert.Equal("次に待っている人がいるので延長できません。", reason);
        // 貸出と予約は、互いの処理を呼び出していない。貸出の側が、備品の状況として待っている人の有無を受け取っている。
        //
        // 引用: ExtendLoanEndpoint.cs#Handle

        // ## 返ってきたカメラは、鈴木さんのもの
        //
        // 4月8日、佐藤さんがカメラを返す。カメラは手元に戻ったが、誰でも借りられるわけではない。
        app.TodayIs(new DateOnly(2026, 4, 8));
        await app.Post<LoanResponse>($"/loans/{loan.Id}/return");
        camera = Assert.Single(await app.Get<EquipmentResponse[]>("/equipment"));
        Assert.Equal(EquipmentAvailability.Held, camera.Availability);

        reason = await app.PostRejected("/loans", new { equipmentId = camera.Id, memberId = tanaka.Id });
        Assert.Equal("この備品は、先に予約した人がいます。", reason);
        // 備品が今どういう状態かは、3つの業務の記録から求めた [[EquipmentSituation]] が1語にまとめる。
        //
        // 引用: EquipmentSituation.cs#Availability
        //
        // 理由: EquipmentSituation

        // ## 渡す前に故障が見つかる
        //
        // 鈴木さんに渡す前に、電源が入らないと分かった。待っている人がいても、修理が先になる。
        var repair = await app.Post<RepairResponse>("/repairs", new
        {
            equipmentId = camera.Id,
            symptom = "電源が入らない",
        });
        reason = await app.PostRejected("/loans", new { equipmentId = camera.Id, memberId = suzuki.Id });
        Assert.Equal("この備品は修理中です。", reason);
        // 理由: Repair.Start

        // ## 鈴木さんが借りる
        //
        // 修理が終わっても、順番は失われていない。
        var completed = await app.StatusOfPost($"/repairs/{repair.Id}/completion");
        Assert.Equal(HttpStatusCode.NoContent, completed);

        await app.Post<LoanResponse>("/loans", new { equipmentId = camera.Id, memberId = suzuki.Id });
        Assert.Empty(await app.Get<ReservationResponse[]>("/reservations"));
        // 鈴木さんが借りると、待っていた予約は役目を終える。予約の一覧からは消えるが、記録は残る。
        #endregion
    }
}
