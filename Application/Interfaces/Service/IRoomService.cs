using Application.DTOs.Room;
using Application.Results;

namespace Application.Interfaces.Service;

public interface IRoomService
{
    Task<Result<CreateRoomResponceDto>> CreateRoom(CreateRoomDto dto);
    Task<Result<GetAllRoomsDto>> GetAllRooms();
    Task<Result<GetRoomByIdDto>> GetRoomById(int id);
    Task<Result<UpdateRoomResponceDto>> UpdateRoom(int id, UpdateRoomDto dto);
    Task<Result<DeleteRoomDto>> DeleteBooking(int id);
}
