namespace Lending.Domain.Catalog;

/// <summary>ある瞬間の備品の状況。貸出、予約、修理の判断に使う材料。</summary>
/// <remarks>
/// 貸出1件や予約1件だけを見ても、備品を貸してよいかは決まらない。
/// 判断に必要な事実をここに集めて渡し、業務ルールが DB を知らずに済むようにする。
/// </remarks>
/// <param name="BorrowerId">借りている人。貸出中でなければ <see langword="null"/>。</param>
/// <param name="IsUnderRepair">修理中かどうか。</param>
/// <param name="WaitingMemberIds">予約して待っている人。先に予約した順。</param>
public sealed record EquipmentSituation(Guid? BorrowerId, bool IsUnderRepair, IReadOnlyList<Guid> WaitingMemberIds)
{
    /// <summary>状況を、借りられるかどうかの1語にまとめる。</summary>
    public EquipmentAvailability Availability =>
        IsUnderRepair ? EquipmentAvailability.UnderRepair
        : BorrowerId is not null ? EquipmentAvailability.OnLoan
        : WaitingMemberIds.Count > 0 ? EquipmentAvailability.Held
        : EquipmentAvailability.Available;
}
