using Lending.Domain.Catalog;
using Lending.Domain.Members;
using Lending.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace Lending.Infrastructure;

/// <summary>1つの備品に対する操作を、順番に処理する。</summary>
public static class EquipmentOperations
{
    /// <summary>備品の行をロックしてから状況を調べ、変更を保存する。</summary>
    /// <remarks>
    /// 調べてから保存するまでの間に、同じ備品が別の人に貸し出されたり、修理に出されたりしうる。
    /// 同じ備品への操作を1列に並べれば、調べた状況は保存が終わるまで変わらない。
    /// </remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="equipmentId">操作する備品の識別子。</param>
    /// <param name="change">備品と状況を受け取り、変更を加える処理。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <returns>備品が見つからなければ <see langword="false"/>。</returns>
    public static async Task<bool> ChangeEquipmentAsync(
        this LendingDbContext db,
        Guid equipmentId,
        Func<Equipment, EquipmentSituation, Task> change,
        CancellationToken cancellation)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellation);
        var equipment = await db.Equipment
            .FromSql($"SELECT * FROM equipment WHERE id = {equipmentId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellation);
        if (equipment is null)
        {
            return false;
        }

        var situations = await db.FindSituationsAsync(cancellation, equipmentId);
        await change(equipment, situations[equipmentId]);
        await db.SaveChangesAsync(cancellation);
        await transaction.CommitAsync(cancellation);
        return true;
    }

    /// <summary>利用者の行をロックして読み込む。同じ人が同時に上限を超えて借りるのを防ぐために使う。</summary>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="memberId">利用者の識別子。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <returns>見つからなければ <see langword="null"/>。</returns>
    public static Task<Member?> LockMemberAsync(
        this LendingDbContext db, Guid memberId, CancellationToken cancellation) =>
        db.Members
            .FromSql($"SELECT * FROM members WHERE id = {memberId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellation);

    /// <summary>備品の状況を、貸出、予約、修理の記録から求める。</summary>
    /// <param name="db">読み込みに使う接続。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <param name="equipmentIds">調べる備品の識別子。</param>
    /// <returns>備品の識別子ごとの状況。</returns>
    public static async Task<IReadOnlyDictionary<Guid, EquipmentSituation>> FindSituationsAsync(
        this LendingDbContext db, CancellationToken cancellation, params Guid[] equipmentIds)
    {
        var borrowers = await db.Loans
            .Where(loan => equipmentIds.Contains(loan.EquipmentId) && loan.ReturnedOn == null)
            .ToDictionaryAsync(loan => loan.EquipmentId, loan => loan.MemberId, cancellation);
        var repairs = await db.Repairs
            .Where(repair => equipmentIds.Contains(repair.EquipmentId) && repair.CompletedOn == null)
            .Select(repair => repair.EquipmentId)
            .ToListAsync(cancellation);
        var waiting = await db.Reservations
            .Where(reservation => equipmentIds.Contains(reservation.EquipmentId)
                && reservation.Status == ReservationStatus.Waiting)
            .OrderBy(reservation => reservation.ReservedAt).ThenBy(reservation => reservation.Id)
            .Select(reservation => new { reservation.EquipmentId, reservation.MemberId })
            .ToListAsync(cancellation);
        var queues = waiting.ToLookup(row => row.EquipmentId, row => row.MemberId);

        return equipmentIds.ToDictionary(id => id, id => new EquipmentSituation(
            borrowers.TryGetValue(id, out var borrower) ? borrower : null,
            repairs.Contains(id),
            [.. queues[id]]));
    }
}
