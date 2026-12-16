using Lending.Domain;

namespace Lending.Domain.Tests;

public class LoanTests
{
    private static readonly DateOnly Today = new(2026, 4, 1);
    private static readonly Equipment Projector = Equipment.Register("プロジェクター");

    [Fact]
    public void 借りてから延長して返すまで()
    {
        #region Lifecycle
        var today = new DateOnly(2026, 4, 1);
        var projector = Equipment.Register("プロジェクター");
        var loan = Loan.Borrow(projector, "佐藤", today);
        Assert.Equal(new DateOnly(2026, 4, 15), loan.DueOn);

        loan.Extend(today.AddDays(10));
        Assert.Equal(new DateOnly(2026, 4, 22), loan.DueOn);

        loan.Return(today.AddDays(20));
        Assert.Equal(LoanStatus.Returned, loan.StatusOn(today.AddDays(20)));
        #endregion
    }

    [Theory]
    [InlineData(14, LoanStatus.Active)]
    [InlineData(15, LoanStatus.Overdue)]
    public void 期限当日までは期限内とみなす(int daysLater, LoanStatus expected)
    {
        var loan = Loan.Borrow(Projector, "佐藤", Today);
        Assert.Equal(expected, loan.StatusOn(Today.AddDays(daysLater)));
    }

    [Fact]
    public void 延長は上限回数まで()
    {
        var loan = Loan.Borrow(Projector, "佐藤", Today);
        Assert.True(loan.CanExtendOn(Today));
        loan.Extend(Today);
        Assert.False(loan.CanExtendOn(Today));
        Assert.Throws<LoanRuleException>(() => loan.Extend(Today));
    }

    [Fact]
    public void 期限切れは延長できないが返却はできる()
    {
        var loan = Loan.Borrow(Projector, "佐藤", Today);
        var late = Today.AddDays(15);
        Assert.Throws<LoanRuleException>(() => loan.Extend(late));
        loan.Return(late);
        Assert.Equal(late, loan.ReturnedOn);
    }

    [Fact]
    public void 返却済みは延長も再返却もできない()
    {
        var loan = Loan.Borrow(Projector, "佐藤", Today);
        loan.Return(Today);
        Assert.Throws<LoanRuleException>(() => loan.Extend(Today));
        Assert.Throws<LoanRuleException>(() => loan.Return(Today));
    }

    [Fact]
    public void 名前は空でも長すぎても断る()
    {
        Assert.Throws<LoanRuleException>(() => Equipment.Register(" "));
        Assert.Throws<LoanRuleException>(() => Equipment.Register(new string('あ', Equipment.MaxNameLength + 1)));
        Assert.Throws<LoanRuleException>(() => Loan.Borrow(Projector, " ", Today));
        Assert.Throws<LoanRuleException>(
            () => Loan.Borrow(Projector, new string('あ', Loan.MaxBorrowerLength + 1), Today));
    }
}
