using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistance.Data;

namespace Infrastructure.Repositories;

public class GuestRepository(AppDbContext context) : IGuestRepository
{
    public async Task CreateGuest(Guest guest)
    {
        context.Guests.Add(guest);
        await context.SaveChangesAsync();
    }

    public async Task DeleteGuest(Guest guest)
    {
        context.Guests.Remove(guest);
        await context.SaveChangesAsync();
    }

    public async Task<IQueryable<Guest>> GetAllGuests()
    {
        return context.Guests.AsQueryable();
    }

    public async Task<Guest?> GetGuestById(int id)
    {
        return await context.Guests.FindAsync(id);
    }

    public async Task UpdateGuest(Guest guest)
    {
        context.Guests.Update(guest);
        await context.SaveChangesAsync();
    }

}
