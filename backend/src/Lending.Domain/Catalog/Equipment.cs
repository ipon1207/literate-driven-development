namespace Lending.Domain.Catalog;

/// <summary>貸し出せる備品1点。</summary>
/// <remarks>
/// 同じ型番の品が3台あれば、3件として登録する。
/// 台数で持つと、どの1台が誰の手元にあるかを追えなくなるため。
/// </remarks>
public sealed class Equipment
{
    /// <summary>備品名の最大文字数。</summary>
    public const int MaxNameLength = 100;

    private Equipment(Guid id, string name, Guid categoryId)
    {
        Id = id;
        Name = name;
        CategoryId = categoryId;
    }

    /// <summary>備品を一意に識別する値。</summary>
    public Guid Id { get; private init; }

    /// <summary>備品の名前。同じ品が複数あるときは「プロジェクター 2号機」のように書き分ける。</summary>
    public string Name { get; private init; }

    /// <summary>備品の分類の識別子。</summary>
    public Guid CategoryId { get; private init; }

    /// <summary>備品の分類。</summary>
    public Category Category { get; private init; } = null!;

    /// <summary>備品を登録する。</summary>
    /// <param name="name">備品の名前。</param>
    /// <param name="category">備品の分類。</param>
    /// <returns>登録した備品。</returns>
    /// <exception cref="RuleViolationException">名前が空か、長すぎる場合。</exception>
    public static Equipment Register(string name, Category category) =>
        new(Guid.CreateVersion7(), Text.Require(name, "備品名", MaxNameLength), category.Id) { Category = category };
}
