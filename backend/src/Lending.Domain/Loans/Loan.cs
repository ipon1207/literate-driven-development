using Lending.Domain.Catalog;
using Lending.Domain.Members;

namespace Lending.Domain.Loans;

/// <summary>備品1点を1人が借りてから返すまでの記録。</summary>
/// <remarks>
/// <para>貸出は次のように移り変わる。</para>
/// <code class="lang-mermaid">
/// stateDiagram-v2
///     direction LR
///     [*] --> Active: 借りる
///     Active --> Active: 延長する
///     Active --> Overdue: 期限を過ぎる
///     Active --> Returned: 返す
///     Overdue --> Returned: 返す
///     Returned --> [*]
/// </code>
/// <para>
/// 期限切れは保存せず、<see cref="StatusOn"/> で日付から毎回求める。
/// 保存すると、日付が変わるたびに全件を更新する処理が必要になり、
/// その処理が止まった日は誤った状態が表示されてしまう。
/// </para>
/// </remarks>
/// <example>
/// <para>借りてから、1回延長して返すまで。</para>
/// <code source="../../../tests/Lending.Domain.Tests/Loans/LoanTests.cs" region="Lifecycle"></code>
/// </example>
public sealed class Loan
{
    private Loan(Guid id, Guid equipmentId, Guid memberId, DateOnly borrowedOn, DateOnly dueOn)
    {
        Id = id;
        EquipmentId = equipmentId;
        MemberId = memberId;
        BorrowedOn = borrowedOn;
        DueOn = dueOn;
    }

    /// <summary>貸出を一意に識別する値。</summary>
    public Guid Id { get; private init; }

    /// <summary>借りた備品の識別子。</summary>
    public Guid EquipmentId { get; private init; }

    /// <summary>借りた備品。</summary>
    public Equipment Equipment { get; private init; } = null!;

    /// <summary>借りた人の識別子。</summary>
    public Guid MemberId { get; private init; }

    /// <summary>借りた人。</summary>
    public Member Member { get; private init; } = null!;

    /// <summary>貸出日。</summary>
    public DateOnly BorrowedOn { get; private init; }

    /// <summary>返却期限。この日のうちに返せば期限内とみなす。</summary>
    public DateOnly DueOn { get; private set; }

    /// <summary>これまでに延長した回数。</summary>
    public int ExtensionCount { get; private set; }

    /// <summary>返却日。未返却なら <see langword="null"/>。</summary>
    public DateOnly? ReturnedOn { get; private set; }

    /// <summary>備品を借りる。</summary>
    /// <remarks>
    /// 期限を過ぎた貸出がある人には、新しく貸さない。
    /// 返さなくても次を借りられると、期限を守る理由がなくなるため。
    /// </remarks>
    /// <param name="equipment">借りる備品。</param>
    /// <param name="member">借りる人。</param>
    /// <param name="facts">貸してよいかを決めるための事実。</param>
    /// <param name="today">貸出日とする日付。</param>
    /// <returns>期限が <see cref="LoanPolicy.LoanDays"/> 日後に設定された貸出。</returns>
    /// <exception cref="RuleViolationException">備品か借りる人の事情で、貸せない場合。</exception>
    public static Loan Borrow(Equipment equipment, Member member, BorrowingFacts facts, DateOnly today)
    {
        if (ReasonNotToLend(member, facts) is { } reason)
        {
            throw new RuleViolationException(reason);
        }

        return new Loan(Guid.CreateVersion7(), equipment.Id, member.Id, today, today.AddDays(LoanPolicy.LoanDays))
        {
            Equipment = equipment,
            Member = member,
        };
    }

    private static string? ReasonNotToLend(Member member, BorrowingFacts facts) => facts.Situation switch
    {
        { IsUnderRepair: true } => "この備品は修理中です。",
        { BorrowerId: not null } => "この備品は貸出中です。",
        { WaitingMemberIds: [var first, ..] } when first != member.Id => "この備品は、先に予約した人がいます。",
        _ when facts.HasOverdue => "期限を過ぎた貸出があります。先に返却してください。",
        _ when facts.OpenLoans >= LoanPolicy.MaxOpenLoans => $"同時に借りられるのは{LoanPolicy.MaxOpenLoans}件までです。",
        _ => null,
    };

    /// <summary>指定した日付から見た状態を求める。</summary>
    /// <param name="today">基準にする日付。</param>
    /// <returns>その日付における状態。</returns>
    public LoanStatus StatusOn(DateOnly today) =>
        ReturnedOn is not null ? LoanStatus.Returned
        : today > DueOn ? LoanStatus.Overdue
        : LoanStatus.Active;

    /// <summary>返却期限を延ばす。</summary>
    /// <remarks>
    /// 新しい期限は今日ではなく元の期限から数える。
    /// 今日から数えると、早めに延長した人ほど損をするため。
    /// 期限切れの後に延長できないのは、延滞を後から帳消しにさせないため。
    /// </remarks>
    /// <param name="today">延長を申し出た日付。</param>
    /// <param name="isAwaited">この備品を予約して待っている人がいるかどうか。</param>
    /// <exception cref="RuleViolationException">
    /// 返却済み、期限切れ、待っている人がいる、または延長回数が上限に達している場合。
    /// </exception>
    public void Extend(DateOnly today, bool isAwaited)
    {
        if (ReasonNotToExtend(today, isAwaited) is { } reason)
        {
            throw new RuleViolationException(reason);
        }

        DueOn = DueOn.AddDays(LoanPolicy.ExtensionDays);
        ExtensionCount++;
    }

    /// <summary>指定した日付に延長できるかどうかを答える。</summary>
    /// <param name="today">基準にする日付。</param>
    /// <param name="isAwaited">この備品を予約して待っている人がいるかどうか。</param>
    /// <returns><see cref="Extend"/> が受け付けるなら <see langword="true"/>。</returns>
    public bool CanExtendOn(DateOnly today, bool isAwaited) => ReasonNotToExtend(today, isAwaited) is null;

    // 可否の表示と実際の拒否が食い違わないよう、条件はここだけに書く。
    private string? ReasonNotToExtend(DateOnly today, bool isAwaited) => StatusOn(today) switch
    {
        LoanStatus.Returned => "返却済みの貸出は延長できません。",
        LoanStatus.Overdue => "期限を過ぎた貸出は延長できません。先に返却してください。",
        _ when isAwaited => "次に待っている人がいるので延長できません。",
        _ when ExtensionCount >= LoanPolicy.MaxExtensions => $"延長できるのは{LoanPolicy.MaxExtensions}回までです。",
        _ => null,
    };

    /// <summary>備品を返す。</summary>
    /// <remarks>期限切れでも受け付ける。返却を断ると、備品が戻らなくなるため。</remarks>
    /// <param name="today">返却日とする日付。</param>
    /// <exception cref="RuleViolationException">すでに返却済みの場合。</exception>
    public void Return(DateOnly today)
    {
        if (ReturnedOn is not null)
        {
            throw new RuleViolationException("この貸出はすでに返却済みです。");
        }

        ReturnedOn = today;
    }
}
