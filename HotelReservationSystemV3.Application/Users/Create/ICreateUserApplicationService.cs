namespace HotelReservationSystemV3.Application.Users.Create;

public interface ICreateUserApplicationService
{
    Task<Guid> CreateAsync(CreateUserRequestInput input);
}
public sealed record CreateUserRequestInput(string Name, string Email);
