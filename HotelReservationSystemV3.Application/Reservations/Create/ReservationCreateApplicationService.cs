using HotelReservationSystemV3.Domain.Abstractions;
using HotelReservationSystemV3.Domain.Reservations;

namespace HotelReservationSystemV3.Application.Reservations.Create;

internal sealed class CreateReservationApplicationService(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork) : ICreateReservationApplicationService
{
    public async Task<Guid> CreateAsync(CreateReservationRequestInput input)
    {
        var reservation = new Reservation(
            input.UserId,
            input.HotelId,
            input.StartDate,
            input.EndDate);

        await reservationRepository.AddAsync(reservation);
        await unitOfWork.SaveChangesAsync();

        return reservation.Id;
    }
}