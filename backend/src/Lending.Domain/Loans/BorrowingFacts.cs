using Lending.Domain.Catalog;

namespace Lending.Domain.Loans;

/// <summary>貸してよいかを決めるために必要な事実。</summary>
/// <param name="Situation">借りようとしている備品の状況。</param>
/// <param name="OpenLoans">その人がまだ返していない貸出の件数。</param>
/// <param name="HasOverdue">その人に、期限を過ぎた貸出があるかどうか。</param>
public sealed record BorrowingFacts(EquipmentSituation Situation, int OpenLoans, bool HasOverdue);
