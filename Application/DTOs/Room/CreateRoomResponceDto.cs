namespace Application.DTOs.Room;

public class CreateRoomResponceDto
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = null!;
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public int CategoryId { get; set; }
}
