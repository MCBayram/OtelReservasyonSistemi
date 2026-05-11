using HotelReservationSystemV3.Domain.Reservations;
using HotelReservationSystemV3.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationSystemV3.Infrastructure.Repositories;
internal sealed class ReservationRepository(ApplicationDbContext dbContext) : IReservationRepository
{
    public async Task AddAsync(Reservation reservation)
    {
        await dbContext.Reservations.AddAsync(reservation);
    }

    public async Task<Reservation?> GetByIdAsync(Guid reservationId)
    {
        var reservation = await dbContext.Reservations
            .Where(x => x.Id == reservationId)
            .FirstOrDefaultAsync();

        return reservation;
    }
}