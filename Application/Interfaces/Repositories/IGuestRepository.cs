using Application.DTOs.Guest;
using Application.Results;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IGuestRepository
{
    Task CreateGuest(Guest guest);
    Task<IQueryable<Guest>> GetAllGuests();
    Task<Guest?> GetGuestById(int id);
    Task UpdateGuest(Guest guest);
    Task DeleteGuest(Guest guest);
}
