using Lending.Domain.Catalog;

namespace Lending.Api.Features.Catalog;

/// <summary>画面に返す備品の情報。</summary>
public sealed record EquipmentResponse
{
    /// <summary>備品を一意に識別する値。</summary>
    public required Guid Id { get; init; }

    /// <summary>備品の名前。</summary>
    /// <example>プロジェクター</example>
    public required string Name { get; init; }

    /// <summary>分類の名前。</summary>
    /// <example>映像機器</example>
    public required string CategoryName { get; init; }

    /// <summary>今、借りられるかどうか。</summary>
    public required EquipmentAvailability Availability { get; init; }

    /// <summary>予約して待っている人数。</summary>
    public required int WaitingCount { get; init; }

    internal static EquipmentResponse From(Equipment equipment, EquipmentSituation situation) => new()
    {
        Id = equipment.Id,
        Name = equipment.Name,
        CategoryName = equipment.Category.Name,
        Availability = situation.Availability,
        WaitingCount = situation.WaitingMemberIds.Count,
    };
}
