using Lending.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lending.Infrastructure.Catalog;

/// <summary><see cref="Equipment"/> を equipment テーブルに対応させる。</summary>
public sealed class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("equipment");
        builder.Property(equipment => equipment.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(equipment => equipment.Name).HasColumnName("name").HasMaxLength(Equipment.MaxNameLength);
        builder.Property(equipment => equipment.CategoryId).HasColumnName("category_id");

        builder.HasOne(equipment => equipment.Category).WithMany()
            .HasForeignKey(equipment => equipment.CategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasAnnotation(ErDiagram.VerbAnnotation, "分類する");
    }
}
