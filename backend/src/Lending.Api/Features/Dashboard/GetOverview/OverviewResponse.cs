namespace Lending.Api.Features.Dashboard.GetOverview;

/// <summary>全体の様子を表す件数。</summary>
public sealed record OverviewResponse
{
    /// <summary>登録されている備品の数。</summary>
    public required int Equipment { get; init; }

    /// <summary>貸出中の数。期限を過ぎたものも含む。</summary>
    public required int OnLoan { get; init; }

    /// <summary>貸出中のうち、期限を過ぎた数。</summary>
    public required int Overdue { get; init; }

    /// <summary>予約して待っている件数。</summary>
    public required int Waiting { get; init; }

    /// <summary>修理中の数。</summary>
    public required int UnderRepair { get; init; }
}
