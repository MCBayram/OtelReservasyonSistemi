using HotelReservationSystemV3.Domain.Users;
using HotelReservationSystemV3.Domain.Hotels;
using HotelReservationSystemV3.Domain.Reservations;
using Microsoft.EntityFrameworkCore;
using HotelReservationSystemV3.Infrastructure.Configurations;

namespace HotelReservationSystemV3.Infrastructure.Context;

public sealed class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<Reservation> Reservations { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserTypeConfiguration());
        modelBuilder.ApplyConfiguration(new HotelTypeConfiguration());
        modelBuilder.ApplyConfiguration(new ReservationTypeConfiguration());
    }
}