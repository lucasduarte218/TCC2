using OnTrack.API.Entities.Companies.Responses;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Users.Responses;

public class CreateUserResponse
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Username { get; set; }
    public required UserType Type { get; set; }
    public GetCompanyResponse? Company { get; set; }
}