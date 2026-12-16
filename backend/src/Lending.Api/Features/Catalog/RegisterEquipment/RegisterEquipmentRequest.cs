namespace Lending.Api.Features.Catalog.RegisterEquipment;

/// <summary>登録する備品。</summary>
public sealed record RegisterEquipmentRequest
{
    /// <summary>備品の名前。</summary>
    /// <example>プロジェクター</example>
    public required string Name { get; init; }

    /// <summary>備品の分類の識別子。</summary>
    public required Guid CategoryId { get; init; }
}
