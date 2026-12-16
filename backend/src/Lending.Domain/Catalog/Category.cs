namespace Lending.Domain.Catalog;

/// <summary>備品の分類。</summary>
public sealed class Category
{
    /// <summary>分類名の最大文字数。</summary>
    public const int MaxNameLength = 50;

    private Category(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    /// <summary>分類を一意に識別する値。</summary>
    public Guid Id { get; private init; }

    /// <summary>分類の名前。</summary>
    public string Name { get; private init; }

    /// <summary>分類を登録する。</summary>
    /// <param name="name">分類の名前。</param>
    /// <returns>登録した分類。</returns>
    /// <exception cref="RuleViolationException">名前が空か、長すぎる場合。</exception>
    public static Category Register(string name) =>
        new(Guid.CreateVersion7(), Text.Require(name, "分類名", MaxNameLength));
}
