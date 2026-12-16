using Lending.Domain.Loans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lending.Infrastructure.Loans;

/// <summary><see cref="Loan"/> を loans テーブルに対応させる。</summary>
/// <remarks>
/// <para>
/// 未返却の貸出は、備品1点につき1件までという制約を部分一意インデックスでも守る。
/// ふだんは <see cref="EquipmentOperations"/> が先に断るので、ここに当たるのは、その手順を通らない不具合があるときだけである。
/// </para>
/// <para>
/// 状態の列は作らない。<see cref="Loan.StatusOn"/> のとおり、期限切れは日付から求めるため。
/// </para>
/// </remarks>
public sealed class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("loans");
        builder.Property(loan => loan.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(loan => loan.EquipmentId).HasColumnName("equipment_id");
        builder.Property(loan => loan.MemberId).HasColumnName("member_id");
        builder.Property(loan => loan.BorrowedOn).HasColumnName("borrowed_on");
        builder.Property(loan => loan.DueOn).HasColumnName("due_on");
        builder.Property(loan => loan.ExtensionCount).HasColumnName("extension_count");
        builder.Property(loan => loan.ReturnedOn).HasColumnName("returned_on");

        builder.HasOne(loan => loan.Equipment).WithMany()
            .HasForeignKey(loan => loan.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasAnnotation(ErDiagram.VerbAnnotation, "貸し出される");

        builder.HasOne(loan => loan.Member).WithMany()
            .HasForeignKey(loan => loan.MemberId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasAnnotation(ErDiagram.VerbAnnotation, "借りる");

        #region OneOpenLoan
        builder.HasIndex(loan => loan.EquipmentId)
            .IsUnique()
            .HasFilter("returned_on IS NULL")
            .HasDatabaseName("ux_loans_open_equipment");
        #endregion
    }
}
