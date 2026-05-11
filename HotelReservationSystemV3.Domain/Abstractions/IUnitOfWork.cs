namespace HotelReservationSystemV3.Domain.Abstractions;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
}