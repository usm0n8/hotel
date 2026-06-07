using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.Configurations;

public class GuestConfiguration : IEntityTypeConfiguration<Guest>
{
    public void Configure(EntityTypeBuilder<Guest> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FullName)
        .IsRequired()
        .HasMaxLength(150);

        builder.HasIndex(x => x.PhoneNumber)
        .IsUnique();

        builder.Property(x => x.PhoneNumber)
        .IsRequired()
        .HasMaxLength(20);

        builder.Property(x => x.Nationality)
        .HasMaxLength(20);
    }

}
