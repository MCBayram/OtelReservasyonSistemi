
using HotelReservationSystemV3.Domain.Abstractions;
using HotelReservationSystemV3.Domain.Users;

namespace HotelReservationSystemV3.Application.Users.Create;

internal sealed class CreateUserApplicationService(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICreateUserApplicationService
{
    public async Task<Guid> CreateAsync(CreateUserRequestInput input)
    {
        var user = new User(input.Name, input.Email);

        await userRepository.AddAsync(user);
        await unitOfWork.SaveChangesAsync();

        return user.Id;
    }
}