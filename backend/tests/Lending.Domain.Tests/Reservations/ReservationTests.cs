using Lending.Domain.Catalog;
using Lending.Domain.Members;
using Lending.Domain.Reservations;

namespace Lending.Domain.Tests.Reservations;

public class ReservationTests
{
    private static readonly DateTimeOffset Now = new(2026, 4, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly EquipmentSituation OnLoan = new(Guid.NewGuid(), IsUnderRepair: false, WaitingMemberIds: []);
    private static readonly Equipment Projector = Equipment.Register("プロジェクター", Category.Register("映像機器"));
    private static readonly Member Suzuki = Member.Register("鈴木");

    [Fact]
    public void 借りられない備品だけを1人1件まで予約できる()
    {
        EquipmentSituation[] refused =
        [
            OnLoan with { BorrowerId = null },
            OnLoan with { BorrowerId = Suzuki.Id },
            OnLoan with { WaitingMemberIds = [Suzuki.Id] },
        ];
        Assert.All(refused, situation =>
            Assert.Throws<RuleViolationException>(() => Reservation.Reserve(Projector, Suzuki, situation, Now)));
        Assert.Equal(ReservationStatus.Waiting, Reservation.Reserve(Projector, Suzuki, OnLoan, Now).Status);
    }

    [Fact]
    public void 終わった予約は変えられない()
    {
        var reservation = Reservation.Reserve(Projector, Suzuki, OnLoan, Now);
        reservation.Cancel();
        Assert.Throws<RuleViolationException>(reservation.Fulfill);
        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
    }
}
