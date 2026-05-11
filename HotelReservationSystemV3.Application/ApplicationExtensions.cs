using HotelReservationSystemV3.Application.Users.Create;
using HotelReservationSystemV3.Application.Hotels.Create;
using HotelReservationSystemV3.Application.Reservations.Create;
using Microsoft.Extensions.DependencyInjection;

namespace HotelReservationSystemV3.Application;

public static class ApplicationExtensions
{
    public static void AddApplication(this IServiceCollection services)
    {
        // User Services
        services.AddScoped<ICreateUserApplicationService, CreateUserApplicationService>();

        // Hotel Services
        services.AddScoped<ICreateHotelApplicationService, CreateHotelApplicationService>();

        // Reservation Services
        services.AddScoped<ICreateReservationApplicationService, CreateReservationApplicationService>();

    }
}