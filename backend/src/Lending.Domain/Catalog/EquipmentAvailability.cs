namespace Lending.Domain.Catalog;

/// <summary>備品を今借りられるかどうか。</summary>
public enum EquipmentAvailability
{
    /// <summary>誰でもすぐに借りられる。</summary>
    Available,

    /// <summary>手元にあるが、先頭で待っている人だけが借りられる。</summary>
    Held,

    /// <summary>貸出中。</summary>
    OnLoan,

    /// <summary>修理中。予約の順番が来ていても借りられない。</summary>
    UnderRepair,
}
