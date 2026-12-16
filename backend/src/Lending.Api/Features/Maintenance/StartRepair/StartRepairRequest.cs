namespace Lending.Api.Features.Maintenance.StartRepair;

/// <summary>修理する備品と症状。</summary>
public sealed record StartRepairRequest
{
    /// <summary>修理する備品の識別子。</summary>
    public required Guid EquipmentId { get; init; }

    /// <summary>どこが悪いのか。</summary>
    /// <example>電源が入らない</example>
    public required string Symptom { get; init; }
}
