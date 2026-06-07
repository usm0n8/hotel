using Application.DTOs.Room;
using Application.Results;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IRoomRepository
{
    Task CreateRoom(Room room);
    Task<IQueryable<Room>> GetAllRooms();
    Task<Room?> GetRoomById(int id);
    Task UpdateRoom(Room room);
    Task DeleteRoom(Room room);
}
