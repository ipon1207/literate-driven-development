using Lending.Domain.Catalog;

namespace Lending.Api.Features.Catalog;

/// <summary>画面に返す分類の情報。</summary>
public sealed record CategoryResponse
{
    /// <summary>分類を一意に識別する値。</summary>
    public required Guid Id { get; init; }

    /// <summary>分類の名前。</summary>
    /// <example>映像機器</example>
    public required string Name { get; init; }

    internal static CategoryResponse From(Category category) => new() { Id = category.Id, Name = category.Name };
}
