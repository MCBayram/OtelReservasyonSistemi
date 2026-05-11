namespace HotelReservationSystemV3.Domain.Reservations;

using HotelReservationSystemV3.Domain.Users;
using HotelReservationSystemV3.Domain.Hotels;

public sealed class Reservation
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid HotelId { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public string Status { get; private set; }

    // Navigation Properties
    public User User { get; private set; } = null!;
    public Hotel Hotel { get; private set; } = null!;

    private Reservation() { } // EF Core için

    public Reservation(Guid userId, Guid hotelId, DateTime startDate, DateTime endDate)
    {
        if (startDate.Date < DateTime.UtcNow.Date)
            throw new ArgumentException("Başlangıç tarihi geçmiş olamaz.");

        if (endDate <= startDate)
            throw new ArgumentException("Bitiş tarihi başlangıçtan sonra olmalıdır.");

        Id = Guid.NewGuid();
        UserId = userId;
        HotelId = hotelId;
        StartDate = startDate;
        EndDate = endDate;
        Status = "Oluşturuldu";
    }

    public void Cancel()
    {
        if (Status == "Tamamlandı")
            throw new InvalidOperationException("Tamamlanmış rezervasyon iptal edilemez.");

        Status = "İptal Edildi";
    }

    public void Complete()
    {
        Status = "Tamamlandı";
    }

    public sealed record CreateReservationRequestInput(Guid UserId, Guid HotelId, DateTime StartDate, DateTime EndDate);
}