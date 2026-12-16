using Lending.Domain.Members;

namespace Lending.Api.Features.Members;

/// <summary>画面に返す利用者の情報。</summary>
public sealed record MemberResponse
{
    /// <summary>利用者を一意に識別する値。</summary>
    public required Guid Id { get; init; }

    /// <summary>利用者の名前。</summary>
    /// <example>佐藤</example>
    public required string Name { get; init; }

    internal static MemberResponse From(Member member) => new() { Id = member.Id, Name = member.Name };
}
