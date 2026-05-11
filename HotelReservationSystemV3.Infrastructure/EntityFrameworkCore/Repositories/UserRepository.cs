using HotelReservationSystemV3.Domain.Users;
using HotelReservationSystemV3.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationSystemV3.Infrastructure.Repositories;

internal sealed class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    public async Task AddAsync(User user)
    {
        await dbContext.Users.AddAsync(user);
    }

    public async Task<User?> GetByIdAsync(Guid userId)
    {
        var user = await dbContext.Users
            .Where(x => x.Id == userId)
            .FirstOrDefaultAsync();

        return user;
    }
}
