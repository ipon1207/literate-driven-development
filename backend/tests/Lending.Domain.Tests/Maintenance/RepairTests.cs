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
        EquipmentSituation[] refused = [Free with { BorrowerId = Guid.NewGuid() }, Free with { IsUnderRepair = true }];
        Assert.All(refused, situation =>
            Assert.Throws<RuleViolationException>(() => Repair.Start(Projector, "映らない", situation, Today)));
    }

    [Fact]
    public void 修理は1度だけ終えられる()
    {
        var repair = Repair.Start(Projector, "映らない", Free, Today);
        repair.Complete(Today);
        Assert.Throws<RuleViolationException>(() => repair.Complete(Today));
    }
}
