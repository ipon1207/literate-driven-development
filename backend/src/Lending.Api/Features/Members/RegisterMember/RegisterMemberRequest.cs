namespace Lending.Api.Features.Members.RegisterMember;

/// <summary>登録する利用者。</summary>
public sealed record RegisterMemberRequest
{
    /// <summary>利用者の名前。</summary>
    /// <example>佐藤</example>
    public required string Name { get; init; }
}
