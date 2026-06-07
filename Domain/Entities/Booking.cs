namespace Domain.Entities;

public class Booking
{
    public int Id { get; set; }
    public List<int> RoomId { get; set; } = [];
    public int GuestId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public decimal TotalPrice { get; set; }
    public List<Room> Rooms { get; set; } = null!;
    public Guest Guest { get; set; } = null!;
}
