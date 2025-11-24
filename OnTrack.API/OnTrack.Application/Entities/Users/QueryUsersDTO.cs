using OnTrack.Application.Entities.Queries;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Users;

public class QueryUsersDTO : GetItemsQueryDTO
{
    public List<UserType> UserTypes { get; init; } = [];
    public long? CompanyId { get; init; }
}