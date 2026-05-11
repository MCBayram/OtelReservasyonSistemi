namespace HotelReservationSystemV3.Domain.Hotels;

using HotelReservationSystemV3.Domain.Reservations;

public sealed class Hotel
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string City { get; private set; }
    public string Address { get; private set; }

    private readonly List<Reservation> _reservations = new();
    public IReadOnlyCollection<Reservation> Reservations => _reservations.AsReadOnly();

    private Hotel() { } // EF Core için

    public Hotel(string name, string city, string address)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Otel adı boş olamaz.");

        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("Şehir bilgisi boş olamaz.");

        Id = Guid.NewGuid();
        Name = name;
        City = city;
        Address = address;
    }

    public void UpdateInfo(string name, string city, string address)
    {
        Name = name;
        City = city;
        Address = address;
    }

    public sealed record CreateHotelRequestInput(string Name, string City, string Address);
}