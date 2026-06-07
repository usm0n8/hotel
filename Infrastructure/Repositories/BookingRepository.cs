using Application.DTOs.Booking;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistance.Data;

namespace Infrastructure.Repositories;

public class BookingRepository(AppDbContext context) : IBookingRepository
{
    public async Task CreateBooking(Booking booking)
    {
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();
    }

    public Task CreateBooking(CreateBookingDto booking)
    {
        throw new NotImplementedException();
    }


    public async Task DeleteBooking(Booking booking)
    {
        context.Bookings.Remove(booking);
        await context.SaveChangesAsync();
    }

    public async Task<IQueryable<Booking>> GetAllBookings()
    {
        return context.Bookings.AsQueryable();
    }

    public async Task<Booking?> GetBookingById(int id)
    {
        return await context.Bookings.FindAsync(id);
    }

    public async Task UpdateBooking(Booking booking)
    {
        context.Bookings.Update(booking);
        await context.SaveChangesAsync();
    }

}
