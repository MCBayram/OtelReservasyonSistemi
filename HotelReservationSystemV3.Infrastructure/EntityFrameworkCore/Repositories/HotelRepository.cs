using HotelReservationSystemV3.Domain.Hotels;
using HotelReservationSystemV3.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationSystemV3.Infrastructure.Repositories;
internal sealed class HotelRepository(ApplicationDbContext dbContext) : IHotelRepository
{
    public async Task AddAsync(Hotel hotel)
    {
        await dbContext.Hotels.AddAsync(hotel);
    }

    public async Task<Hotel?> GetByIdAsync(Guid hotelId)
    {
        var hotel = await dbContext.Hotels
            .Where(x => x.Id == hotelId)
            .FirstOrDefaultAsync();

        return hotel;
    }
}
