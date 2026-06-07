namespace Domain.Entities;

public class Guest
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? Nationality { get; set; }
    public List<Booking> Booking { get; set; } = [];
}
