using Lending.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Lending.Infrastructure;

/// <summary>備品と貸出を読み書きする。</summary>
/// <remarks>
/// DB の制約違反のうち、業務ルールを表すものだけを <see cref="LoanRuleException"/> に直す。
/// ほかの失敗は不具合や障害なので、そのまま上に伝える。
/// </remarks>
/// <param name="db">読み書きに使う接続。</param>
public sealed class LendingStore(LendingDbContext db)
{
    /// <summary>すべての備品を、今借りられるかどうかと合わせて名前順に返す。</summary>
    /// <param name="cancellation">中断の通知。</param>
    /// <returns>備品と、借りられるかどうかの組。</returns>
    public async Task<IReadOnlyList<(Equipment Equipment, bool IsAvailable)>> ListEquipmentAsync(
        CancellationToken cancellation = default)
    {
        var rows = await db.Equipment.AsNoTracking()
            .OrderBy(equipment => equipment.Name)
            .Select(equipment => new
            {
                Equipment = equipment,
                IsAvailable = !db.Loans.Any(loan => loan.EquipmentId == equipment.Id && loan.ReturnedOn == null),
            })
            .ToListAsync(cancellation);
        return [.. rows.Select(row => (row.Equipment, row.IsAvailable))];
    }

    /// <summary>備品を1件探す。</summary>
    /// <param name="id">探す備品の識別子。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <returns>見つからなければ <see langword="null"/>。</returns>
    public Task<Equipment?> FindEquipmentAsync(Guid id, CancellationToken cancellation = default) =>
        db.Equipment.SingleOrDefaultAsync(equipment => equipment.Id == id, cancellation);

    /// <summary>すべての貸出を、返却期限の近い順に返す。</summary>
    /// <param name="cancellation">中断の通知。</param>
    /// <returns>備品の情報も読み込んだ貸出の一覧。</returns>
    public async Task<IReadOnlyList<Loan>> ListLoansAsync(CancellationToken cancellation = default) =>
        await db.Loans.AsNoTracking()
            .Include(loan => loan.Equipment)
            .OrderBy(loan => loan.DueOn).ThenBy(loan => loan.Id)
            .ToListAsync(cancellation);

    /// <summary>貸出を1件探す。</summary>
    /// <param name="id">探す貸出の識別子。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <returns>見つからなければ <see langword="null"/>。</returns>
    public Task<Loan?> FindLoanAsync(Guid id, CancellationToken cancellation = default) =>
        db.Loans.Include(loan => loan.Equipment).SingleOrDefaultAsync(loan => loan.Id == id, cancellation);

    /// <summary>新しい備品を保存の対象に加える。</summary>
    /// <param name="equipment">加える備品。</param>
    public void Add(Equipment equipment) => db.Equipment.Add(equipment);

    /// <summary>新しい貸出を保存の対象に加える。</summary>
    /// <param name="loan">加える貸出。</param>
    public void Add(Loan loan) => db.Loans.Add(loan);

    /// <summary>ここまでの変更を保存する。</summary>
    /// <param name="cancellation">中断の通知。</param>
    /// <exception cref="LoanRuleException">
    /// 備品がすでに貸出中の場合、または同じ貸出を別の人が先に変更した場合。
    /// </exception>
    /// <returns>保存の完了を表すタスク。</returns>
    public async Task SaveAsync(CancellationToken cancellation = default)
    {
        try
        {
            await db.SaveChangesAsync(cancellation);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new LoanRuleException("ほかの操作と重なりました。最新の状態を確かめてください。");
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: LoanConfiguration.OneOpenLoanPerEquipment,
        })
        {
            throw new LoanRuleException("この備品は貸出中です。");
        }
    }
}
