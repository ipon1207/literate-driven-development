namespace Lending.Api;

internal static class ClockExtensions
{
    /// <summary>サーバーの設定した地域での、今日の日付。</summary>
    public static DateOnly Today(this TimeProvider clock) => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
}
