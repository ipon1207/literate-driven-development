using Lending.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lending.Infrastructure;

/// <summary><see cref="Loan"/> を loans テーブルに対応させる。</summary>
/// <remarks>
/// <para>
/// 未返却の貸出は、備品1点につき1件までという制約を部分一意インデックスで守る。
/// 保存前に検索して確かめるだけでは、2人が同時に借りたときに両方とも通ってしまうため。
/// </para>
/// <para>
/// 状態の列は作らない。<see cref="Loan.StatusOn"/> のとおり、期限切れは日付から求めるため。
/// </para>
/// </remarks>
public sealed class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    /// <summary>1つの備品が二重に貸し出されるのを防ぐインデックスの名前。</summary>
    public const string OneOpenLoanPerEquipment = "ux_loans_open_equipment";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("loans");
        builder.Property(loan => loan.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(loan => loan.EquipmentId).HasColumnName("equipment_id");
        builder.Property(loan => loan.Borrower).HasColumnName("borrower").HasMaxLength(Loan.MaxBorrowerLength);
        builder.Property(loan => loan.BorrowedOn).HasColumnName("borrowed_on");
        builder.Property(loan => loan.DueOn).HasColumnName("due_on");
        builder.Property(loan => loan.ExtensionCount).HasColumnName("extension_count");
        builder.Property(loan => loan.ReturnedOn).HasColumnName("returned_on");

        // PostgreSQL が全行に持つ xmin を使い、読んでから書くまでの間の変更を見つける
        builder.Property<uint>("Version").IsRowVersion();

        builder.HasOne(loan => loan.Equipment).WithMany()
            .HasForeignKey(loan => loan.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasAnnotation(ErDiagram.VerbAnnotation, "貸し出される");

        #region OneOpenLoan
        builder.HasIndex(loan => loan.EquipmentId)
            .IsUnique()
            .HasFilter("returned_on IS NULL")
            .HasDatabaseName(OneOpenLoanPerEquipment);
        #endregion
    }
}
