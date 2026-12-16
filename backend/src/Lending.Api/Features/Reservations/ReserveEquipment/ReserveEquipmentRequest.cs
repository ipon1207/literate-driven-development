namespace Lending.Api.Features.Reservations.ReserveEquipment;

/// <summary>予約する備品と待つ人。</summary>
public sealed record ReserveEquipmentRequest
{
    /// <summary>予約する備品の識別子。</summary>
    public required Guid EquipmentId { get; init; }

    /// <summary>待つ人の識別子。</summary>
    public required Guid MemberId { get; init; }
}
