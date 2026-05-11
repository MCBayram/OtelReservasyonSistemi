using System;
using System.Collections.Generic;
using System.Text;

namespace HotelReservationSystemV3.Domain.Users;

public interface IUserRepository
{
    Task AddAsync(User user);
    Task<User?> GetByIdAsync(Guid userId);
}