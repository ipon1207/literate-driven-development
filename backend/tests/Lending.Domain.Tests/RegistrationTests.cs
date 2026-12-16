using Lending.Domain.Catalog;
using Lending.Domain.Members;

namespace Lending.Domain.Tests;

public class RegistrationTests
{
    [Theory]
    [InlineData("  ", "利用者名を入力してください。")]
    [InlineData("佐藤\n太郎", "利用者名に使えない文字が含まれています。")]
    public void 利用者名として使えない文字列は断る(string name, string reason) =>
        Rules.Rejects(reason, () => Member.Register(name));

    [Fact]
    public void 名前は上限ちょうどまで受け取る()
    {
        var longest = new string('あ', Member.MaxNameLength);
        Assert.Equal(longest, Member.Register($" {longest} ").Name);
        Rules.Rejects("利用者名は100文字以内で入力してください。", () => Member.Register(longest + "あ"));
    }

    [Fact]
    public void 備品は分類とともに登録する()
    {
        var category = Category.Register("映像機器");
        var equipment = Equipment.Register("カメラ", category);
        Assert.Equal(("カメラ", "映像機器", category.Id), (equipment.Name, equipment.Category.Name, equipment.CategoryId));
        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.NotEqual(Guid.Empty, equipment.Id);
        Rules.Rejects("備品名を入力してください。", () => Equipment.Register("", category));
        Rules.Rejects("分類名を入力してください。", () => Category.Register(""));
    }
}
