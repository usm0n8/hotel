using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasMany(x => x.Rooms)
        .WithOne(x => x.Booking)
        .HasForeignKey(x => x.Id)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Guest)
        .WithMany(x => x.Booking)
        .HasForeignKey(x => x.GuestId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.CheckIn)
        .HasDefaultValueSql("now()");

        builder.Property(x => x.CheckOut)
        .IsRequired();

        builder.Property(x => x.TotalPrice)
        .HasPrecision(18,2);
    }
}
