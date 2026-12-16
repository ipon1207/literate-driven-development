using Lending.Domain.Maintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lending.Infrastructure.Maintenance;

/// <summary><see cref="Repair"/> を repairs テーブルに対応させる。</summary>
public sealed class RepairConfiguration : IEntityTypeConfiguration<Repair>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Repair> builder)
    {
        builder.ToTable("repairs");
        builder.Property(repair => repair.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(repair => repair.EquipmentId).HasColumnName("equipment_id");
        builder.Property(repair => repair.Symptom).HasColumnName("symptom").HasMaxLength(Repair.MaxSymptomLength);
        builder.Property(repair => repair.StartedOn).HasColumnName("started_on");
        builder.Property(repair => repair.CompletedOn).HasColumnName("completed_on");

        builder.HasOne(repair => repair.Equipment).WithMany()
            .HasForeignKey(repair => repair.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasAnnotation(ErDiagram.VerbAnnotation, "修理される");

        builder.HasIndex(repair => repair.EquipmentId)
            .IsUnique()
            .HasFilter("completed_on IS NULL")
            .HasDatabaseName("ux_repairs_open_equipment");
    }
}
