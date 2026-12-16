using Lending.Domain.Catalog;
using Lending.Domain.Maintenance;

namespace Lending.Domain.Tests.Maintenance;

public class RepairTests
{
    private static readonly DateOnly Today = new(2026, 4, 1);
    private static readonly EquipmentSituation Free = new(BorrowerId: null, IsUnderRepair: false, WaitingMemberIds: []);
    private static readonly Equipment Projector = Equipment.Register("プロジェクター", Category.Register("映像機器"));

    [Fact]
    public void 貸出中か修理中なら修理に出せない()
    {
        Rules.Rejects(
            "貸出中の備品は修理に出せません。先に返却してください。", () => Start(Free with { BorrowerId = Guid.NewGuid() }));
        Rules.Rejects("この備品はすでに修理中です。", () => Start(Free with { IsUnderRepair = true }));
        Rules.Rejects("症状を入力してください。", () => Repair.Start(Projector, "", Free, Today));
    }

    [Fact]
    public void 何がどう悪いかを記録する()
    {
        var repair = Start(Free);
        Assert.Same(Projector, repair.Equipment);
        Assert.Equal((Projector.Id, "映らない", Today), (repair.EquipmentId, repair.Symptom, repair.StartedOn));
    }

    private static Repair Start(EquipmentSituation situation) => Repair.Start(Projector, "映らない", situation, Today);

    [Fact]
    public void 修理は1度だけ終えられる()
    {
        var repair = Start(Free);
        repair.Complete(Today);
        Assert.Equal(Today, repair.CompletedOn);
        Rules.Rejects("この修理はすでに終わっています。", () => repair.Complete(Today));
    }
}
