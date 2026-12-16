namespace Lending.Infrastructure;

/// <summary>ER 図を生成するための、モデルへの書き込み。</summary>
public static class ErDiagram
{
    /// <summary>関係線に添える動詞を書く注釈の名前。親から子に向かって読む。</summary>
    /// <remarks>テーブル定義からは読み取れない、業務での言い方を残すために使う。</remarks>
    public const string VerbAnnotation = "ErDiagram:Verb";
}
