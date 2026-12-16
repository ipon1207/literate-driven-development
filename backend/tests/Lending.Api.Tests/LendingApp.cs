using System.Linq.Expressions;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Lending.Domain.Loans;
using Lending.Domain.Maintenance;
using Lending.Domain.Reservations;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Testcontainers.PostgreSql;

namespace Lending.Api.Tests;

/// <summary>テストの舞台。本物の API と PostgreSQL を動かし、日付だけを自由に進められる。</summary>
public sealed class LendingApp : IAsyncLifetime
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18").Build();
    private readonly FakeTimeProvider _clock = new();
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _http = null!;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            host.UseSetting("ConnectionStrings:Lending", _postgres.GetConnectionString());
            host.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(_clock));
        });
        _http = _factory.CreateClient();
        using var scope = _factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<LendingDbContext>().Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    public void TodayIs(DateOnly date) => _clock.AdjustTime(new DateTimeOffset(date, new TimeOnly(9, 0), TimeSpan.Zero));

    public async Task<T> Get<T>(string path) => (await _http.GetFromJsonAsync<T>(path, Json))!;

    public async Task<T> Post<T>(string path, object? body = null)
    {
        using var response = await _http.PostAsJsonAsync(path, body, Json);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }

    public async Task<HttpStatusCode> StatusOfPost(string path, object? body = null)
    {
        using var response = await _http.PostAsJsonAsync(path, body, Json);
        return response.StatusCode;
    }

    /// <summary>断られるはずの操作を送り、利用者に見せる理由を返す。</summary>
    public async Task<string?> PostRejected(string path, object? body = null)
    {
        using var response = await _http.PostAsJsonAsync(path, body, Json);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ProblemDetails>(Json))!.Detail;
    }

    /// <summary>API の応答には識別子の組が載らないので、記録を DB から直接調べる。</summary>
    public Task<List<Loan>> FindOpenLoans() => Find<Loan>(loan => loan.ReturnedOn == null);

    public Task<List<Reservation>> FindWaiting() => Find<Reservation>(row => row.Status == ReservationStatus.Waiting);

    public Task<List<Repair>> FindOpenRepairs() => Find<Repair>(repair => repair.CompletedOn == null);

    private async Task<List<T>> Find<T>(Expression<Func<T, bool>> condition)
        where T : class
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LendingDbContext>();
        return await db.Set<T>().AsNoTracking().Where(condition).ToListAsync();
    }
}
