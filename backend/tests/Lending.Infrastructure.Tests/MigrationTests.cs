using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Testcontainers.PostgreSql;

namespace Lending.Infrastructure.Tests;

public sealed class MigrationTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18").Build();

    public Task InitializeAsync() => _postgres.StartAsync();

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    [Fact]
    public async Task 利用者の導入前の貸出を失わずに移行し元にも戻せる()
    {
        await using var db = new LendingDbContext(
            new DbContextOptionsBuilder<LendingDbContext>().UseNpgsql(_postgres.GetConnectionString()).Options);
        var migrator = db.GetService<IMigrator>();
        await migrator.MigrateAsync("Initial");
        await db.Database.ExecuteSqlRawAsync(
            """
            INSERT INTO equipment (id, name) VALUES
                ('00000000-0000-0000-0000-000000000001', 'プロジェクター'),
                ('00000000-0000-0000-0000-000000000002', 'カメラ');
            INSERT INTO loans (id, equipment_id, borrower, borrowed_on, due_on, extension_count) VALUES
                (gen_random_uuid(), '00000000-0000-0000-0000-000000000001', '佐藤', '2026-04-01', '2026-04-15', 0),
                (gen_random_uuid(), '00000000-0000-0000-0000-000000000002', '佐藤', '2026-04-01', '2026-04-15', 0);
            """);

        await migrator.MigrateAsync();

        var loans = await db.Loans.Include(loan => loan.Member).Include(loan => loan.Equipment.Category).ToListAsync();
        Assert.Equal(2, loans.Count);
        Assert.Equal("佐藤", Assert.Single(await db.Members.ToListAsync()).Name);
        Assert.All(loans, loan => Assert.Equal("未分類", loan.Equipment.Category.Name));

        await migrator.MigrateAsync("Initial");
        var borrowers = await db.Database.SqlQueryRaw<string>("SELECT borrower FROM loans").ToListAsync();
        Assert.Equal(["佐藤", "佐藤"], borrowers);
    }
}
