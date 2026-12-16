namespace Lending.Domain.Loans;

/// <summary>ある日付から見た貸出の状態。</summary>
public enum LoanStatus
{
    /// <summary>貸出中で、返却期限を過ぎていない。期限当日もここに含む。</summary>
    Active,

    /// <summary>返却期限を過ぎたのに、まだ返却されていない。</summary>
    Overdue,

    /// <summary>返却済み。ここから別の状態へは移らない。</summary>
    Returned,
}
