using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.RoomNumber)
        .IsUnique();

        builder.Property(x => x.RoomNumber)
        .IsRequired()
        .HasMaxLength(100);

        builder.Property(x => x.Price)
        .HasPrecision(18,2);

        builder.Property(x => x.Capacity)
        .IsRequired();

        builder.HasOne(x => x.Category)
        .WithMany(x => x.Rooms)
        .HasForeignKey(x => x.CategoryId)
        .OnDelete(DeleteBehavior.Cascade);
    }

}
