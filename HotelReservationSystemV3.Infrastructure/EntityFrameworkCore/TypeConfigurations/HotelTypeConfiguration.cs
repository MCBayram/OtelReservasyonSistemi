using HotelReservationSystemV3.Domain.Hotels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelReservationSystemV3.Infrastructure.Configurations;

internal sealed class HotelTypeConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("hotels");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .HasColumnName("name");

        builder.Property(x => x.City)
            .HasMaxLength(100)
            .HasColumnName("city");

        builder.Property(x => x.Address)
            .HasMaxLength(500)
            .HasColumnName("address");

        // Hotel (1) --- (N) Reservation
        builder.HasMany(x => x.Reservations)
            .WithOne(x => x.Hotel)
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
