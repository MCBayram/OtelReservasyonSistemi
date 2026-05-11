using HotelReservationSystemV3.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelReservationSystemV3.Domain.Hotels;

public interface IHotelRepository
{
    Task AddAsync(Hotel hotel);
    Task<Hotel?> GetByIdAsync(Guid hotelId);
}
