using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Lending.Infrastructure;

/// <summary>マイグレーションと ER 図の生成のために、API を起動せずにモデルを組み立てる。</summary>
/// <remarks>
/// 接続先は環境変数 <c>ConnectionStrings__Lending</c> で渡す。
/// ER 図の生成とマイグレーションの追加は DB に接続しないので、なくても動く。
/// </remarks>
public sealed class LendingDbContextFactory : IDesignTimeDbContextFactory<LendingDbContext>
{
    /// <inheritdoc />
    public LendingDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<LendingDbContext>()
            .UseNpgsql(Environment.GetEnvironmentVariable("ConnectionStrings__Lending"))
            .Options);
}
