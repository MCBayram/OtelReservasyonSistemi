using HotelReservationSystemV3.Domain.Abstractions;
using HotelReservationSystemV3.Domain.Hotels;

namespace HotelReservationSystemV3.Application.Hotels.Create;

internal sealed class CreateHotelApplicationService(
    IHotelRepository hotelRepository,
    IUnitOfWork unitOfWork) : ICreateHotelApplicationService
{
    public async Task<Guid> CreateAsync(CreateHotelRequestInput input)
    {
        var hotel = new Hotel(input.Name, input.City, input.Address);

        await hotelRepository.AddAsync(hotel);
        await unitOfWork.SaveChangesAsync();

        return hotel.Id;
    }
}