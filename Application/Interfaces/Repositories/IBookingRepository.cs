using Application.DTOs.Booking;
using Application.Results;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBookingRepository
{
    Task CreateBooking(CreateBookingDto booking);
    Task<IQueryable<Booking>> GetAllBookings();
    Task<Booking?> GetBookingById(int id);
    Task UpdateBooking(Booking booking);
    Task DeleteBooking(Booking booking);
}
