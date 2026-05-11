using HotelReservationSystemV3.Domain.Abstractions;
using HotelReservationSystemV3.Infrastructure.Context;

namespace HotelReservationSystemV3.Infrastructure.Repositories;

internal sealed class UnitOfWork(ApplicationDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}