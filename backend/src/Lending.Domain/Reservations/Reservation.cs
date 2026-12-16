using Lending.Domain.Catalog;
using Lending.Domain.Members;

namespace Lending.Domain.Reservations;

/// <summary>借りられない備品を、順番に待つための予約。</summary>
/// <remarks>
/// 順番が来た人が借りに来なくても、予約は自動では消えない。
/// 何日待つかは運用してみないと決められないので、今は手で取り消してもらう。
/// </remarks>
public sealed class Reservation
{
    private Reservation(Guid id, Guid equipmentId, Guid memberId, DateTimeOffset reservedAt)
    {
        Id = id;
        EquipmentId = equipmentId;
        MemberId = memberId;
        ReservedAt = reservedAt;
    }

    /// <summary>予約を一意に識別する値。</summary>
    public Guid Id { get; private init; }

    /// <summary>待っている備品の識別子。</summary>
    public Guid EquipmentId { get; private init; }

    /// <summary>待っている備品。</summary>
    public Equipment Equipment { get; private init; } = null!;

    /// <summary>待っている人の識別子。</summary>
    public Guid MemberId { get; private init; }

    /// <summary>待っている人。</summary>
    public Member Member { get; private init; } = null!;

    /// <summary>予約した日時。順番はこの早い順で決まる。</summary>
    public DateTimeOffset ReservedAt { get; private init; }

    /// <summary>予約の状態。</summary>
    public ReservationStatus Status { get; private set; } = ReservationStatus.Waiting;

    /// <summary>順番待ちに加わる。</summary>
    /// <remarks>
    /// すぐに借りられる備品は予約できない。
    /// 使う予定が決まる前に押さえられると、今使いたい人が借りられなくなるため。
    /// </remarks>
    /// <param name="equipment">待つ備品。</param>
    /// <param name="member">待つ人。</param>
    /// <param name="situation">備品の今の状況。</param>
    /// <param name="now">予約した日時。</param>
    /// <returns>待っている状態の予約。</returns>
    /// <exception cref="RuleViolationException">すぐに借りられる、自分が借りている、または予約済みの場合。</exception>
    public static Reservation Reserve(
        Equipment equipment, Member member, EquipmentSituation situation, DateTimeOffset now)
    {
        var reason = situation switch
        {
            { Availability: EquipmentAvailability.Available } => "この備品は今すぐ借りられます。",
            _ when situation.BorrowerId == member.Id => "自分が借りている備品は予約できません。",
            _ when situation.WaitingMemberIds.Contains(member.Id) => "この備品はすでに予約しています。",
            _ => null,
        };
        return reason is null
            ? new Reservation(Guid.CreateVersion7(), equipment.Id, member.Id, now)
            {
                Equipment = equipment,
                Member = member,
            }
            : throw new RuleViolationException(reason);
    }

    /// <summary>順番が来て借りたことを記録する。</summary>
    /// <exception cref="RuleViolationException">待っている状態ではない場合。</exception>
    public void Fulfill() => Close(ReservationStatus.Fulfilled);

    /// <summary>予約を取り消す。</summary>
    /// <exception cref="RuleViolationException">待っている状態ではない場合。</exception>
    public void Cancel() => Close(ReservationStatus.Cancelled);

    private void Close(ReservationStatus status) =>
        Status = Status == ReservationStatus.Waiting
            ? status
            : throw new RuleViolationException("この予約はすでに終わっています。");
}
