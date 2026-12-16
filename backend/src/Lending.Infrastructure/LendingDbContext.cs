using Lending.Domain.Catalog;
using Lending.Domain.Loans;
using Lending.Domain.Maintenance;
using Lending.Domain.Members;
using Lending.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace Lending.Infrastructure;

/// <summary>貸出に関わるテーブルの入口。</summary>
/// <param name="options">接続先などの設定。</param>
public sealed class LendingDbContext(DbContextOptions<LendingDbContext> options) : DbContext(options)
{
    /// <summary>備品の分類。</summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>貸し出せる備品。</summary>
    public DbSet<Equipment> Equipment => Set<Equipment>();

    /// <summary>備品を借りる人。</summary>
    public DbSet<Member> Members => Set<Member>();

    /// <summary>貸出の記録。返却済みも残す。</summary>
    public DbSet<Loan> Loans => Set<Loan>();

    /// <summary>予約の記録。終わった予約も残す。</summary>
    public DbSet<Reservation> Reservations => Set<Reservation>();

    /// <summary>修理の記録。終わった修理も残す。</summary>
    public DbSet<Repair> Repairs => Set<Repair>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LendingDbContext).Assembly);
}
