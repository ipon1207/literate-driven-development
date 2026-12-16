namespace Lending.Api.Features.Catalog.RegisterCategory;

/// <summary>登録する分類。</summary>
public sealed record RegisterCategoryRequest
{
    /// <summary>分類の名前。</summary>
    /// <example>映像機器</example>
    public required string Name { get; init; }
}
