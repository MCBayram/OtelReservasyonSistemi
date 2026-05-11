namespace HotelReservationSystemV3.Application.Reservations.Create;

public interface ICreateReservationApplicationService
{
    Task<Guid> CreateAsync(CreateReservationRequestInput input);
}
public sealed record CreateReservationRequestInput(
    Guid UserId,
    Guid HotelId,
    DateTime StartDate,
    DateTime EndDate);
