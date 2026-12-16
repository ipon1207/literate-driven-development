using Lending.Domain.Catalog;
using Lending.Domain.Loans;
using Lending.Domain.Maintenance;
using Lending.Domain.Members;
using Lending.Domain.Reservations;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Lending.Infrastructure.Tests;

/// <summary>行のロックを通らない不具合があっても、DB が最後に止めることを確かめる。</summary>
public sealed class ConstraintTests : IAsyncLifetime
{
    private static readonly DateOnly Today = new(2026, 4, 1);
    private static readonly EquipmentSituation Free = new(BorrowerId: null, IsUnderRepair: false, WaitingMemberIds: []);
    private static readonly EquipmentSituation OnLoan = Free with { BorrowerId = Guid.NewGuid() };
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18").Build();
    private readonly Equipment _camera = Equipment.Register("カメラ", Category.Register("映像機器"));
    private readonly Member _sato = Member.Register("佐藤");
    private LendingDbContext _db = null!;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _db = new LendingDbContext(
            new DbContextOptionsBuilder<LendingDbContext>().UseNpgsql(_postgres.GetConnectionString()).Options);
        await _db.Database.MigrateAsync();
        _db.AddRange(_camera, _sato);
        await _db.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    private Loan Borrow() => Loan.Borrow(_camera, _sato, new BorrowingFacts(Free, OpenLoans: 0, HasOverdue: false), Today);

    private Repair StartRepair() => Repair.Start(_camera, "映らない", Free, Today);

    private Reservation Reserve() => Reservation.Reserve(_camera, _sato, OnLoan, DateTimeOffset.UnixEpoch);

    [Fact]
    public async Task 未返却の貸出は備品1点に1件だけ()
    {
        var returned = Borrow();
        returned.Return(Today);
        await Save(returned, Borrow());
        await AssertRejected("ux_loans_open_equipment", Borrow());
    }

    [Fact]
    public async Task 終わっていない修理は備品1点に1件だけ()
    {
        var completed = StartRepair();
        completed.Complete(Today);
        await Save(completed, StartRepair());
        await AssertRejected("ux_repairs_open_equipment", StartRepair());
    }

    [Fact]
    public async Task 待っている予約は同じ人と備品で1件だけ()
    {
        var cancelled = Reserve();
        cancelled.Cancel();
        await Save(cancelled, Reserve());
        await AssertRejected("ux_reservations_waiting_member", Reserve());
    }

    private async Task Save(params object[] records)
    {
        _db.AddRange(records);
        await _db.SaveChangesAsync();
    }

    private async Task AssertRejected(string constraint, object record)
    {
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => Save(record));
        Assert.Equal(constraint, Assert.IsType<PostgresException>(error.InnerException).ConstraintName);
    }
}
