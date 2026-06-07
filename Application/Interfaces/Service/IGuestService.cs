using Application.DTOs.Guest;
using Application.Results;

namespace Application.Interfaces.Service;

public interface IGuestService
{
    Task<Result<CreateGuestResponceDto>> CreateGuest(CreateGuestDto dto);
    Task<Result<GetAllGuestsDto>> GetAllGuests();
    Task<Result<GetGuestByIdDto>> GetGuestById(int id);
    Task<Result<UpdateGuestResponceDto>> UpdateGuest(int id, UpdateGuestDto dto);
    Task<Result<DeleteGuestDto>> DeleteGuest(int id);
}
