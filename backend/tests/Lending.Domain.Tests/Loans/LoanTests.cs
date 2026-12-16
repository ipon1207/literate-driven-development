using Lending.Domain.Catalog;
using Lending.Domain.Loans;
using Lending.Domain.Members;

namespace Lending.Domain.Tests.Loans;

public class LoanTests
{
    private static readonly DateOnly Today = new(2026, 4, 1);
    private static readonly EquipmentSituation Free = new(BorrowerId: null, IsUnderRepair: false, WaitingMemberIds: []);
    private static readonly BorrowingFacts NoProblem = new(Free, OpenLoans: 0, HasOverdue: false);
    private static readonly Equipment Projector = Equipment.Register("プロジェクター", Category.Register("映像機器"));
    private static readonly Member Sato = Member.Register("佐藤");

    private static Loan Borrow() => Loan.Borrow(Projector, Sato, NoProblem, Today);

    [Fact]
    public void 借りてから延長して返すまで()
    {
        #region Lifecycle
        var today = new DateOnly(2026, 4, 1);
        var loan = Loan.Borrow(Projector, Sato, NoProblem, today);
        Assert.Equal(new DateOnly(2026, 4, 15), loan.DueOn);

        loan.Extend(today.AddDays(10), isAwaited: false);
        Assert.Equal(new DateOnly(2026, 4, 22), loan.DueOn);

        loan.Return(today.AddDays(20));
        Assert.Equal(LoanStatus.Returned, loan.StatusOn(today.AddDays(20)));
        #endregion
    }

    [Theory]
    [InlineData(14, LoanStatus.Active)]
    [InlineData(15, LoanStatus.Overdue)]
    public void 期限当日までは期限内とみなす(int daysLater, LoanStatus expected) =>
        Assert.Equal(expected, Borrow().StatusOn(Today.AddDays(daysLater)));

    [Fact]
    public void 延長は上限回数まで()
    {
        var loan = Borrow();
        Assert.True(loan.CanExtendOn(Today, isAwaited: false));
        loan.Extend(Today, isAwaited: false);
        Assert.False(loan.CanExtendOn(Today, isAwaited: false));
        Rules.Rejects("延長できるのは1回までです。", () => loan.Extend(Today, isAwaited: false));
    }

    [Fact]
    public void 待っている人がいれば延長できない()
    {
        var loan = Borrow();
        Assert.False(loan.CanExtendOn(Today, isAwaited: true));
        Rules.Rejects("次に待っている人がいるので延長できません。", () => loan.Extend(Today, isAwaited: true));
    }

    [Fact]
    public void 期限切れは延長できないが返却はできる()
    {
        var loan = Borrow();
        var late = Today.AddDays(15);
        Rules.Rejects("期限を過ぎた貸出は延長できません。先に返却してください。", () => loan.Extend(late, isAwaited: false));
        loan.Return(late);
        Assert.Equal(late, loan.ReturnedOn);
    }

    [Fact]
    public void 返却済みは延長も再返却もできない()
    {
        var loan = Borrow();
        loan.Return(Today);
        Rules.Rejects("返却済みの貸出は延長できません。", () => loan.Extend(Today, isAwaited: false));
        Rules.Rejects("この貸出はすでに返却済みです。", () => loan.Return(Today));
    }

    public static TheoryData<BorrowingFacts, string> Refusals => new()
    {
        { NoProblem with { Situation = Free with { IsUnderRepair = true } }, "この備品は修理中です。" },
        { NoProblem with { Situation = Free with { BorrowerId = Guid.NewGuid() } }, "この備品は貸出中です。" },
        { NoProblem with { Situation = Free with { WaitingMemberIds = [Guid.NewGuid(), Sato.Id] } }, "この備品は、先に予約した人がいます。" },
        { NoProblem with { HasOverdue = true }, "期限を過ぎた貸出があります。先に返却してください。" },
        { NoProblem with { OpenLoans = 3 }, "同時に借りられるのは3件までです。" },
    };

    [Theory]
    [MemberData(nameof(Refusals))]
    public void 備品か借りる人に事情があれば理由を添えて断る(BorrowingFacts facts, string reason) =>
        Rules.Rejects(reason, () => Loan.Borrow(Projector, Sato, facts, Today));

    [Fact]
    public void 誰が何を借りたかを記録する()
    {
        var loan = Borrow();
        Assert.Same(Projector, loan.Equipment);
        Assert.Same(Sato, loan.Member);
        Assert.Equal((Projector.Id, Sato.Id, Today), (loan.EquipmentId, loan.MemberId, loan.BorrowedOn));
    }

    [Fact]
    public void 先頭で待っている人は借りられる() =>
        Loan.Borrow(Projector, Sato, NoProblem with { Situation = Free with { WaitingMemberIds = [Sato.Id] } }, Today);
}
