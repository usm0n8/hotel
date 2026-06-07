namespace Application.DTOs.Booking;

public class CreateBookingDto
{
    public List<int> RoomId { get; set; } = [];
    public int GuestId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
}
