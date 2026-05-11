namespace HotelReservationSystemV3.Application.Hotels.Create;

public interface ICreateHotelApplicationService
{
    Task<Guid> CreateAsync(CreateHotelRequestInput input);
}
public sealed record CreateHotelRequestInput(string Name, string City, string Address);

