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
        Rules.Rejects("この備品は今すぐ借りられます。", () => Reserve(OnLoan with { BorrowerId = null }));
        Rules.Rejects("自分が借りている備品は予約できません。", () => Reserve(OnLoan with { BorrowerId = Suzuki.Id }));
        Rules.Rejects("この備品はすでに予約しています。", () => Reserve(OnLoan with { WaitingMemberIds = [Suzuki.Id] }));

        var reservation = Reserve(OnLoan);
        Assert.Equal(ReservationStatus.Waiting, reservation.Status);
        Assert.Same(Projector, reservation.Equipment);
        Assert.Same(Suzuki, reservation.Member);
        Assert.Equal((Projector.Id, Suzuki.Id, Now), (reservation.EquipmentId, reservation.MemberId, reservation.ReservedAt));
    }

    private static Reservation Reserve(EquipmentSituation situation) =>
        Reservation.Reserve(Projector, Suzuki, situation, Now);

    [Fact]
    public void 終わった予約は変えられない()
    {
        var reservation = Reservation.Reserve(Projector, Suzuki, OnLoan, Now);
        reservation.Cancel();
        Rules.Rejects("この予約はすでに終わっています。", reservation.Fulfill);
        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
    }
}
