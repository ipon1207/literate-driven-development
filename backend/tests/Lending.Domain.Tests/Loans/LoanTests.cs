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
        Assert.Throws<RuleViolationException>(() => loan.Extend(Today, isAwaited: false));
    }

    [Fact]
    public void 待っている人がいれば延長できない()
    {
        var loan = Borrow();
        Assert.False(loan.CanExtendOn(Today, isAwaited: true));
        Assert.Throws<RuleViolationException>(() => loan.Extend(Today, isAwaited: true));
    }

    [Fact]
    public void 期限切れは延長できないが返却はできる()
    {
        var loan = Borrow();
        var late = Today.AddDays(15);
        Assert.Throws<RuleViolationException>(() => loan.Extend(late, isAwaited: false));
        loan.Return(late);
        Assert.Equal(late, loan.ReturnedOn);
    }

    [Fact]
    public void 返却済みは延長も再返却もできない()
    {
        var loan = Borrow();
        loan.Return(Today);
        Assert.Throws<RuleViolationException>(() => loan.Extend(Today, isAwaited: false));
        Assert.Throws<RuleViolationException>(() => loan.Return(Today));
    }

    [Fact]
    public void 備品か借りる人に事情があれば貸さない()
    {
        BorrowingFacts[] refused =
        [
            NoProblem with { Situation = Free with { IsUnderRepair = true } },
            NoProblem with { Situation = Free with { BorrowerId = Guid.NewGuid() } },
            NoProblem with { Situation = Free with { WaitingMemberIds = [Guid.NewGuid(), Sato.Id] } },
            NoProblem with { HasOverdue = true },
            NoProblem with { OpenLoans = LoanPolicy.MaxOpenLoans },
        ];
        Assert.All(refused, facts =>
            Assert.Throws<RuleViolationException>(() => Loan.Borrow(Projector, Sato, facts, Today)));
    }

    [Fact]
    public void 先頭で待っている人は借りられる() =>
        Loan.Borrow(Projector, Sato, NoProblem with { Situation = Free with { WaitingMemberIds = [Sato.Id] } }, Today);

    [Fact]
    public void 名前は空でも長すぎても断る()
    {
        Assert.Throws<RuleViolationException>(() => Member.Register(" "));
        Assert.Throws<RuleViolationException>(() => Member.Register(new string('あ', Member.MaxNameLength + 1)));
    }
}
