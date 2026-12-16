namespace Lending.Domain.Members;

/// <summary>備品を借りる人。</summary>
public sealed class Member
{
    /// <summary>名前の最大文字数。</summary>
    public const int MaxNameLength = 100;

    private Member(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    /// <summary>利用者を一意に識別する値。</summary>
    public Guid Id { get; private init; }

    /// <summary>利用者の名前。同姓同名の人がいるときは、部署を添えて書き分ける。</summary>
    public string Name { get; private init; }

    /// <summary>利用者を登録する。</summary>
    /// <param name="name">利用者の名前。</param>
    /// <returns>登録した利用者。</returns>
    /// <exception cref="RuleViolationException">名前が空か、長すぎる場合。</exception>
    public static Member Register(string name) =>
        new(Guid.CreateVersion7(), Text.Require(name, "利用者名", MaxNameLength));
}
