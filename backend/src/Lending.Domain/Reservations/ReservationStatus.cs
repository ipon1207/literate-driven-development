namespace Lending.Domain.Reservations;

/// <summary>予約の状態。</summary>
public enum ReservationStatus
{
    /// <summary>順番を待っている。</summary>
    Waiting,

    /// <summary>順番が来て、備品を借りた。</summary>
    Fulfilled,

    /// <summary>借りる前に取り消した。</summary>
    Cancelled,
}
