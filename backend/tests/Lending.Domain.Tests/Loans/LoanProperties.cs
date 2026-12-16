using CsCheck;
using Lending.Domain.Catalog;
using Lending.Domain.Loans;
using Lending.Domain.Members;
using Lending.Domain.Reservations;

namespace Lending.Domain.Tests.Loans;

/// <summary>例を選ばず、どんな操作の順番や状況でも成り立つ約束を確かめる。</summary>
public class LoanProperties
{
    private static readonly DateOnly Start = new(2026, 4, 1);
    private static readonly EquipmentSituation Free = new(BorrowerId: null, IsUnderRepair: false, WaitingMemberIds: []);
    private static readonly Equipment Camera = Equipment.Register("カメラ", Category.Register("映像機器"));
    private static readonly Member Me = Member.Register("佐藤");
    private static readonly Guid[] People = [Me.Id, Guid.NewGuid(), Guid.NewGuid()];

    private static readonly Gen<EquipmentSituation> Situations =
        from borrower in Gen.Int[-1, People.Length - 1]
        from isUnderRepair in Gen.Bool
        from waiting in Gen.Shuffle(People)
        from count in Gen.Int[0, People.Length]
        select new EquipmentSituation(borrower < 0 ? null : People[borrower], isUnderRepair, waiting[..count]);

    private static readonly Gen<(int Days, bool IsReturn, bool IsAwaited)[]> Operations =
        Gen.Select(Gen.Int[0, 12], Gen.Frequency((1, Gen.Const(true)), (4, Gen.Const(false))), Gen.Bool).Array[0, 8];

    private static readonly Gen<string> Names = Gen.Frequency(
        (5, Gen.Char['a', 'z']), (1, Gen.OneOf(' ', '　', '\n', '\0'))).Array[0, 120].Select(letters => new string(letters));

    [Fact]
    public void どの順番で延長や返却をしても期限と回数の約束を守る() => Operations.Sample(operations =>
    {
        var loan = Loan.Borrow(Camera, Me, new BorrowingFacts(Free, OpenLoans: 0, HasOverdue: false), Start);
        var today = Start;
        foreach (var (days, isReturn, isAwaited) in operations)
        {
            today = today.AddDays(days);
            var before = (loan.DueOn, loan.ExtensionCount, loan.ReturnedOn);
            var canExtend = loan.CanExtendOn(today, isAwaited);
            var isAccepted = Accepts(() =>
            {
                if (isReturn)
                {
                    loan.Return(today);
                }
                else
                {
                    loan.Extend(today, isAwaited);
                }
            });

            // 画面に見せる可否と、実際の結果は必ず一致する
            Assert.Equal(isReturn ? before.ReturnedOn is null : canExtend, isAccepted);
            if (!isAccepted)
            {
                Assert.Equal(before, (loan.DueOn, loan.ExtensionCount, loan.ReturnedOn));
            }

            Assert.InRange(loan.ExtensionCount, 0, LoanPolicy.MaxExtensions);
            Assert.Equal(
                Start.AddDays(LoanPolicy.LoanDays + (loan.ExtensionCount * LoanPolicy.ExtensionDays)), loan.DueOn);
            Assert.Equal(loan.ReturnedOn is not null, loan.StatusOn(today) == LoanStatus.Returned);
        }
    });

    [Fact]
    public void 本人に事情がなければ借りるか待つかのどちらか一方ができる() => Situations.Sample(situation =>
    {
        var canBorrow = Accepts(() => Loan.Borrow(Camera, Me, new BorrowingFacts(situation, 0, HasOverdue: false), Start));
        var canReserve = Accepts(() => Reservation.Reserve(Camera, Me, situation, DateTimeOffset.UnixEpoch));
        var isInvolved = situation.BorrowerId == Me.Id || situation.WaitingMemberIds.Contains(Me.Id);

        Assert.False(canBorrow && canReserve);
        Assert.True(canBorrow || canReserve || isInvolved);
    });

    [Fact]
    public void 期限切れがあるか上限に達していれば備品の状況によらず借りられない() =>
        Gen.Select(Situations, Gen.Int[0, 10], Gen.Bool).Sample((situation, openLoans, hasOverdue) =>
        {
            var isAccepted = Accepts(() =>
                Loan.Borrow(Camera, Me, new BorrowingFacts(situation, openLoans, hasOverdue), Start));
            Assert.False(isAccepted && (hasOverdue || openLoans >= LoanPolicy.MaxOpenLoans));
        });

    [Fact]
    public void どんな名前も整えて受け取るか断るかのどちらか() => Names.Sample(name =>
    {
        Member? member = null;
        if (Accepts(() => member = Member.Register(name)))
        {
            Assert.Equal(name.Trim(), member!.Name);
            Assert.InRange(member.Name.Length, 1, Member.MaxNameLength);
            Assert.DoesNotContain(member.Name, char.IsControl);
        }
    });

    private static bool Accepts(Action operation)
    {
        try
        {
            operation();
            return true;
        }
        catch (RuleViolationException)
        {
            return false;
        }
    }
}
