using Lending.Domain.Reservations;

namespace Lending.Api.Features.Reservations;

/// <summary>画面に返す予約の情報。</summary>
public sealed record ReservationResponse
{
    /// <summary>予約を一意に識別する値。</summary>
    public required Guid Id { get; init; }

    /// <summary>待っている備品の名前。</summary>
    /// <example>プロジェクター</example>
    public required string EquipmentName { get; init; }

    /// <summary>待っている人の名前。</summary>
    /// <example>鈴木</example>
    public required string MemberName { get; init; }

    /// <summary>予約した日時。</summary>
    public required DateTimeOffset ReservedAt { get; init; }

    internal static ReservationResponse From(Reservation reservation) => new()
    {
        Id = reservation.Id,
        EquipmentName = reservation.Equipment.Name,
        MemberName = reservation.Member.Name,
        ReservedAt = reservation.ReservedAt,
    };
}
