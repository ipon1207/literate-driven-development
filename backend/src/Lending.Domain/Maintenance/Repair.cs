using Lending.Domain.Catalog;

namespace Lending.Domain.Maintenance;

/// <summary>備品1点を修理に出してから戻るまでの記録。</summary>
public sealed class Repair
{
    /// <summary>症状の最大文字数。</summary>
    public const int MaxSymptomLength = 200;

    private Repair(Guid id, Guid equipmentId, string symptom, DateOnly startedOn)
    {
        Id = id;
        EquipmentId = equipmentId;
        Symptom = symptom;
        StartedOn = startedOn;
    }

    /// <summary>修理を一意に識別する値。</summary>
    public Guid Id { get; private init; }

    /// <summary>修理する備品の識別子。</summary>
    public Guid EquipmentId { get; private init; }

    /// <summary>修理する備品。</summary>
    public Equipment Equipment { get; private init; } = null!;

    /// <summary>どこが悪いのか。</summary>
    public string Symptom { get; private init; }

    /// <summary>修理に出した日。</summary>
    public DateOnly StartedOn { get; private init; }

    /// <summary>修理が終わった日。修理中なら <see langword="null"/>。</summary>
    public DateOnly? CompletedOn { get; private set; }

    /// <summary>備品を修理に出す。</summary>
    /// <remarks>
    /// 貸出中の備品は受け付けない。手元にない物を修理中にすると、
    /// 借りている人への返却の催促が止まってしまうため。
    /// 待っている人がいても修理には出せる。壊れた物を渡すわけにはいかないため。
    /// </remarks>
    /// <param name="equipment">修理する備品。</param>
    /// <param name="symptom">どこが悪いのか。</param>
    /// <param name="situation">備品の今の状況。</param>
    /// <param name="today">修理に出す日付。</param>
    /// <returns>修理中の記録。</returns>
    /// <exception cref="RuleViolationException">貸出中か、すでに修理中の場合。</exception>
    public static Repair Start(Equipment equipment, string symptom, EquipmentSituation situation, DateOnly today)
    {
        if (situation.BorrowerId is not null)
        {
            throw new RuleViolationException("貸出中の備品は修理に出せません。先に返却してください。");
        }

        if (situation.IsUnderRepair)
        {
            throw new RuleViolationException("この備品はすでに修理中です。");
        }

        return new Repair(Guid.CreateVersion7(), equipment.Id, Text.Require(symptom, "症状", MaxSymptomLength), today)
        {
            Equipment = equipment,
        };
    }

    /// <summary>修理を終える。</summary>
    /// <param name="today">修理が終わった日付。</param>
    /// <exception cref="RuleViolationException">すでに終わっている場合。</exception>
    public void Complete(DateOnly today) =>
        CompletedOn = CompletedOn is null ? today : throw new RuleViolationException("この修理はすでに終わっています。");
}
