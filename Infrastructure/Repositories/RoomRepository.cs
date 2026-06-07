using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistance.Data;

namespace Infrastructure.Repositories;

public class RoomRepository(AppDbContext context) : IRoomRepository
{
    public async Task CreateRoom(Room room)
    {
        context.Rooms.Add(room);
        await context.SaveChangesAsync();
    }

    public async Task DeleteRoom(Room room)
    {
        context.Rooms.Remove(room);
        await context.SaveChangesAsync();
    }

    public async Task<IQueryable<Room>> GetAllRooms()
    {
        return context.Rooms.AsQueryable();
    }

    public async Task<Room?> GetRoomById(int id)
    {
        return await context.Rooms.FindAsync(id);
    }

    public async Task UpdateRoom(Room room)
    {
        context.Rooms.Update(room);
        await context.SaveChangesAsync();
    }

}
