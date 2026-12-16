using Lending.Domain;
using Microsoft.EntityFrameworkCore;

namespace Lending.Infrastructure;

/// <summary>貸出に関わるテーブルの入口。</summary>
/// <param name="options">接続先などの設定。</param>
public sealed class LendingDbContext(DbContextOptions<LendingDbContext> options) : DbContext(options)
{
    /// <summary>貸し出せる備品。</summary>
    public DbSet<Equipment> Equipment => Set<Equipment>();

    /// <summary>貸出の記録。返却済みも残す。</summary>
    public DbSet<Loan> Loans => Set<Loan>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LendingDbContext).Assembly);
}
