using Lending.Domain.Maintenance;

namespace Lending.Api.Features.Maintenance;

/// <summary>画面に返す修理の情報。</summary>
public sealed record RepairResponse
{
    /// <summary>修理を一意に識別する値。</summary>
    public required Guid Id { get; init; }

    /// <summary>修理する備品の名前。</summary>
    /// <example>プロジェクター</example>
    public required string EquipmentName { get; init; }

    /// <summary>どこが悪いのか。</summary>
    /// <example>電源が入らない</example>
    public required string Symptom { get; init; }

    /// <summary>修理に出した日。</summary>
    public required DateOnly StartedOn { get; init; }

    internal static RepairResponse From(Repair repair) => new()
    {
        Id = repair.Id,
        EquipmentName = repair.Equipment.Name,
        Symptom = repair.Symptom,
        StartedOn = repair.StartedOn,
    };
}
