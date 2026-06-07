using Application.DTOs.Booking;
using Application.Results;

namespace Application.Interfaces.Service;

public interface IBookingService
{
    Task<Result<CreateBookingResponceDto>> CreateBooking(CreateBookingDto dto);
    Task<Result<GetAllBookingsDto>> GetAllBookings();
    Task<Result<GetBookingByIdDto>> GetBookingById(int id);
    Task<Result<UpdateBookingResponceDto>> UpdateBooking(int id, UpdateBookingDto dto);
    Task<Result<DeleteBookingDto>> DeleteBooking(int id);
}
