using Lending.Domain;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Lending.Infrastructure.Tests;

/// <summary>本物の PostgreSQL で確かめる。部分一意インデックスと xmin は、代用の DB では再現できないため。</summary>
public sealed class LendingStoreTests : IAsyncLifetime
{
    private static readonly DateOnly Today = new(2026, 4, 1);
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18").Build();
    private readonly Equipment _projector = Equipment.Register("プロジェクター");

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        await using var db = Connect();
        await db.Database.MigrateAsync();
        db.Equipment.Add(_projector);
        await db.SaveChangesAsync();
    }

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    [Fact]
    public async Task 貸出中の備品は借りられず返却後は借りられる()
    {
        var first = await BorrowAsync("佐藤");
        await Assert.ThrowsAsync<LoanRuleException>(() => BorrowAsync("鈴木"));

        await using (var db = Connect())
        {
            var store = new LendingStore(db);
            Assert.False(Assert.Single(await store.ListEquipmentAsync()).IsAvailable);
            (await store.FindLoanAsync(first))!.Return(Today);
            await store.SaveAsync();
            Assert.True(Assert.Single(await store.ListEquipmentAsync()).IsAvailable);
        }

        await BorrowAsync("鈴木");
        await using var after = Connect();
        Assert.Equal(2, (await new LendingStore(after).ListLoansAsync()).Count);
    }

    [Fact]
    public async Task 同時に延長しても1回分しか延びない()
    {
        var id = await BorrowAsync("佐藤");
        await using var db1 = Connect();
        await using var db2 = Connect();
        var (store1, store2) = (new LendingStore(db1), new LendingStore(db2));
        var (loan1, loan2) = (await store1.FindLoanAsync(id), await store2.FindLoanAsync(id));

        loan1!.Extend(Today);
        loan2!.Extend(Today);
        await store1.SaveAsync();
        await Assert.ThrowsAsync<LoanRuleException>(() => store2.SaveAsync());

        await using var db3 = Connect();
        Assert.Equal(1, (await new LendingStore(db3).FindLoanAsync(id))!.ExtensionCount);
    }

    private async Task<Guid> BorrowAsync(string borrower)
    {
        await using var db = Connect();
        var store = new LendingStore(db);
        var loan = Loan.Borrow((await store.FindEquipmentAsync(_projector.Id))!, borrower, Today);
        store.Add(loan);
        await store.SaveAsync();
        return loan.Id;
    }

    private LendingDbContext Connect() =>
        new(new DbContextOptionsBuilder<LendingDbContext>().UseNpgsql(_postgres.GetConnectionString()).Options);
}
