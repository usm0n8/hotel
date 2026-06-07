using System.Security.Cryptography.X509Certificates;
using Application.DTOs.Booking;
using Application.Interfaces.Repositories;
using Application.Interfaces.Service;
using Application.Results;
using Domain.Entities;

namespace Application.Service;

public class BookingService(IBookingRepository repository) : IBookingService
{
    int id = 0;
    public async Task<Result<CreateBookingResponceDto>> CreateBooking(CreateBookingDto dto)
    {
        var booking = new CreateBookingDto()
        {
            CheckIn = dto.CheckIn,
            CheckOut = dto.CheckOut,
            GuestId = dto.GuestId,
            RoomId = dto.RoomId
        };

        await repository.CreateBooking(booking);
        id++;
        
        var res = new CreateBookingResponceDto()
        {
            Id = id,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            GuestId = booking.GuestId,
            RoomId = booking.RoomId
        };

        return Result<CreateBookingResponceDto>.Ok(res);
    }

    public Task<Result<DeleteBookingDto>> DeleteBooking(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Result<GetAllBookingsDto>> GetAllBookings()
    {
        throw new NotImplementedException();
    }

    public Task<Result<GetBookingByIdDto>> GetBookingById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Result<UpdateBookingResponceDto>> UpdateBooking(int id, UpdateBookingDto dto)
    {
        throw new NotImplementedException();
    }

}
