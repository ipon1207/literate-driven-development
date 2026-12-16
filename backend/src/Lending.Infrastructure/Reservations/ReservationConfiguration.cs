using Lending.Domain.Reservations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lending.Infrastructure.Reservations;

/// <summary><see cref="Reservation"/> を reservations テーブルに対応させる。</summary>
/// <remarks>
/// 状態は数値ではなく名前で保存する。DB を直接見たときに意味が分かり、
/// 列挙型の並びを変えても過去の記録の意味が変わらないようにするため。
/// </remarks>
public sealed class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("reservations");
        builder.Property(reservation => reservation.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(reservation => reservation.EquipmentId).HasColumnName("equipment_id");
        builder.Property(reservation => reservation.MemberId).HasColumnName("member_id");
        builder.Property(reservation => reservation.ReservedAt).HasColumnName("reserved_at");
        builder.Property(reservation => reservation.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20);

        builder.HasOne(reservation => reservation.Equipment).WithMany()
            .HasForeignKey(reservation => reservation.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasAnnotation(ErDiagram.VerbAnnotation, "予約される");

        builder.HasOne(reservation => reservation.Member).WithMany()
            .HasForeignKey(reservation => reservation.MemberId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasAnnotation(ErDiagram.VerbAnnotation, "予約する");

        builder.HasIndex(reservation => new { reservation.EquipmentId, reservation.MemberId })
            .IsUnique()
            .HasFilter("status = 'Waiting'")
            .HasDatabaseName("ux_reservations_waiting_member");
    }
}
