namespace Application.DTOs.Guest;

public class CreateGuestDto
{
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? Nationality { get; set; }
}
