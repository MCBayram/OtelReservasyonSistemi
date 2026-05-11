namespace HotelReservationSystemV3.Domain.Users;

using HotelReservationSystemV3.Domain.Reservations;

public sealed class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }

    private readonly List<Reservation> _reservations = new();
    public IReadOnlyCollection<Reservation> Reservations => _reservations.AsReadOnly();

    private User() { } // EF Core için

    public User(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("İsim boş olamaz.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            throw new ArgumentException("Geçerli bir e-posta adresi gereklidir.");

        Id = Guid.NewGuid();
        Name = name;
        Email = email;
    }

    public void UpdateProfile(string newName, string newEmail)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("İsim boş olamaz.");

        if (string.IsNullOrWhiteSpace(newEmail) || !newEmail.Contains("@"))
            throw new ArgumentException("Geçersiz e-posta formatı.");

        Name = newName;
        Email = newEmail;
    }

    public sealed record UpdateUserRequestInput(Guid Id, string Name, string Email);
}