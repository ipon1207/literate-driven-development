using Lending.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lending.Infrastructure;

/// <summary><see cref="Equipment"/> を equipment テーブルに対応させる。</summary>
public sealed class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("equipment");
        builder.Property(equipment => equipment.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(equipment => equipment.Name).HasColumnName("name").HasMaxLength(Equipment.MaxNameLength);
    }
}
