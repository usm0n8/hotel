namespace Application.DTOs.Guest;

public class CreateGuestResponceDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? Nationality { get; set; }
}
