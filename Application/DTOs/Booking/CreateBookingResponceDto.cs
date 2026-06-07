namespace Application.DTOs.Booking;

public class CreateBookingResponceDto
{
    public int Id { get; set; }
    public List<int> RoomId { get; set; } = [];
    public int GuestId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public decimal TotalPrice { get; set; }
}
