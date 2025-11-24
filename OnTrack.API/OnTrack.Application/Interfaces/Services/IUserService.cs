using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Entities.Users;

namespace OnTrack.Application.Interfaces.Services;

public interface IUsersService
{
    Task<UpdateUserResultDTO> UpdateAsync(string username, UpdateUserDTO updateUserDTO, CancellationToken cancellationToken);
    Task<GetUserResultDTO> GetAsync(string username, CancellationToken cancellationToken);
    Task<GetItemsQueryResultDTO<GetUserResultDTO>> QueryAsync(QueryUsersDTO queryUsersDTO, CancellationToken cancellationToken);
    Task DeleteAsync(string username, CancellationToken cancellationToken);
    Task<CheckUsernameAvailabilityResultDTO> CheckUsernameAvailability(CheckUsernameAvailabilityDTO dto, CancellationToken cancellationToken);
}