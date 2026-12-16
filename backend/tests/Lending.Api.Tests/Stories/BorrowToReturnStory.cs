using Lending.Api.Features.Catalog;
using Lending.Api.Features.Loans;
using Lending.Api.Features.Members;
using Lending.Domain.Loans;

namespace Lending.Api.Tests.Stories;

/// <summary>備品を借りてから返すまで</summary>
/// <remarks>
/// #region Story の中が、そのままリファレンスの読み物になる。
/// 「引用」は実装を、「理由」はそこに書かれたコメントを差し込む。
/// 二重角括弧の名前はリンクになる。どれも、名前が見つからなければ生成が失敗する。
/// </remarks>
public sealed class BorrowToReturnStory(LendingApp app) : IClassFixture<LendingApp>
{
    [Fact]
    public async Task 備品を借りてから返すまで()
    {
        #region Story
        // 1台のプロジェクターが貸し出され、戻ってくるまでを追う。
        // 途中で、別の人も借りようとし、期限が延び、その期限も過ぎる。
        // それぞれの場面で、どのコードが何を判断しているかを見ていく。
        //
        // 場面ごとのコードは、本物の API と DB を動かすテストの一部である。
        // ここに書かれたとおりに動くことは、毎回確かめられている。

        // ## 備品と利用者を登録する
        //
        // 貸し出すには、備品と、借りる人が登録されている必要がある。
        var category = await app.Post<CategoryResponse>("/categories", new { name = "映像機器" });
        var projector = await app.Post<EquipmentResponse>("/equipment", new
        {
            name = "プロジェクター",
            categoryId = category.Id,
        });
        var sato = await app.Post<MemberResponse>("/members", new { name = "佐藤" });
        var suzuki = await app.Post<MemberResponse>("/members", new { name = "鈴木" });
        // 登録の単位は、品名ではなく1点ずつの現物にしている。
        //
        // 理由: Equipment

        // ## 佐藤さんが借りる
        //
        // 4月1日、佐藤さんがこのプロジェクターを借りる。
        app.TodayIs(new DateOnly(2026, 4, 1));
        var loan = await app.Post<LoanResponse>("/loans", new
        {
            equipmentId = projector.Id,
            memberId = sato.Id,
        });

        Assert.Equal(LoanStatus.Active, loan.Status);
        Assert.Equal(new DateOnly(2026, 4, 15), loan.DueOn);
        // 受け付けた API は、判断に必要な事実を集めてドメインに渡し、結果を保存する。
        // API 自身は、貸してよいかどうかも、期限の決め方も知らない。
        //
        // 引用: BorrowEquipmentEndpoint.cs#Handle
        //
        // 期限を決めているのは [[Loan.Borrow]] である。
        //
        // 引用: Loan.cs#Borrow
        //
        // 日数は [[LoanPolicy.LoanDays]] に置いてある。
        //
        // 理由: LoanPolicy.LoanDays

        // ## 鈴木さんも借りようとする
        //
        // 同じ日に、鈴木さんも同じプロジェクターを借りようとする。しかし、もう佐藤さんの手元にある。
        var reason = await app.PostRejected("/loans", new
        {
            equipmentId = projector.Id,
            memberId = suzuki.Id,
        });
        Assert.Equal("この備品は貸出中です。", reason);
        // 断る理由は、ドメインの1か所で決めている。
        //
        // 引用: Loan.cs#ReasonNotToLend
        //
        // 貸出1件からは、ほかの貸出や予約が見えない。そこで、備品の今の状況を [[EquipmentSituation]] にまとめて渡している。
        //
        // では、2人がまったく同時に借りたらどうなるか。状況を調べてから保存するまでの間に、もう1人が割り込むかもしれない。
        // これを防ぐのが [[EquipmentOperations.ChangeEquipmentAsync]] である。
        //
        // 引用: EquipmentOperations.cs#ChangeEquipmentAsync
        //
        // 理由: EquipmentOperations.ChangeEquipmentAsync

        // ## 佐藤さんが期限を延ばす
        //
        // 4月10日、佐藤さんはもう少し使いたくなり、延長を申し出る。
        app.TodayIs(new DateOnly(2026, 4, 10));
        loan = await app.Post<LoanResponse>($"/loans/{loan.Id}/extension");
        Assert.Equal(new DateOnly(2026, 4, 22), loan.DueOn);
        // 新しい期限は、申し出た日ではなく、元の期限から数えられている。
        //
        // 理由: Loan.Extend
        //
        // もう一度延ばそうとすると、今度は断られる。
        Assert.False(loan.CanExtend);
        reason = await app.PostRejected($"/loans/{loan.Id}/extension");
        Assert.Equal("延長できるのは1回までです。", reason);
        // こちらも、断る理由は1か所で決めている。
        //
        // 引用: Loan.cs#ReasonNotToExtend
        //
        // 画面は、この条件を自分では判定しない。同じ理由から求めた可否を API から受け取り、ボタンを無効にするだけである。

        // ## 期限を過ぎる
        //
        // 4月23日になった。プロジェクターはまだ戻っていない。
        app.TodayIs(new DateOnly(2026, 4, 23));
        loan = Assert.Single(await app.Get<LoanResponse[]>("/loans"));
        Assert.Equal(LoanStatus.Overdue, loan.Status);
        // この間、誰も貸出を更新していない。それでも状態は変わっている。
        // [[Loan.StatusOn]] が、尋ねられるたびに日付から求めているためだ。
        //
        // 引用: Loan.cs#StatusOn
        //
        // 理由: Loan
        //
        // 画面では、[[describeDue]] が状態と期限を短い言葉に直す。佐藤さんには「1日超過」と見える。
        //
        // 引用: due.ts#describeDue

        // ## 佐藤さんが返す
        //
        // 翌日、佐藤さんがプロジェクターを返す。
        app.TodayIs(new DateOnly(2026, 4, 24));
        loan = await app.Post<LoanResponse>($"/loans/{loan.Id}/return");
        Assert.Equal(LoanStatus.Returned, loan.Status);
        // 期限は過ぎていたが、延長と違って断られない。
        //
        // 引用: Loan.cs#Return
        //
        // 理由: Loan.Return

        // ## 鈴木さんの番になる
        //
        // 4月1日に断られた鈴木さんが、今度は借りられる。
        var next = await app.Post<LoanResponse>("/loans", new
        {
            equipmentId = projector.Id,
            memberId = suzuki.Id,
        });
        Assert.Equal(LoanStatus.Active, next.Status);
        // 佐藤さんの貸出は消えずに、返却済みの記録として残る。
        // プロジェクターは、新しい貸出とともにまた同じ道をたどる。
        #endregion
    }
}
