namespace Lending.Api.Features.Loans.BorrowEquipment;

/// <summary>借りる備品と借りる人。</summary>
public sealed record BorrowEquipmentRequest
{
    /// <summary>借りる備品の識別子。</summary>
    public required Guid EquipmentId { get; init; }

    /// <summary>借りる人の識別子。</summary>
    public required Guid MemberId { get; init; }
}
