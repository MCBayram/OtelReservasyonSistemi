using System;
using System.Collections.Generic;
using System.Text;

namespace HotelReservationSystemV3.Domain.Reservations;

public interface IReservationRepository
{
    Task AddAsync(Reservation reservation);
    Task<Reservation?> GetByIdAsync(Guid reservationId);
}
