using AutoMapper;
using OnTrack.API.Entities.Users;
using OnTrack.API.Entities.Users.Requests;
using OnTrack.API.Entities.Users.Responses;
using OnTrack.Application.Entities.Users;

namespace OnTrack.API.Mapping.Profiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<CreateUserRequest, CreateUserDTO>();
        CreateMap<CreateUserResultDTO, CreateUserResponse>();
        CreateMap<GetUserResultDTO, GetUserResponse>();

        CreateMap<ResetPasswordRequest, ResetPasswordDTO>();
        CreateMap<ResetPasswordResultDTO, ResetPasswordResponse>();

        CreateMap<RequestPasswordResetRequest, RequestPasswordResetDTO>();
        CreateMap<RequestPasswordResetResultDTO, RequestPasswordResetResponse>();

        CreateMap<ActivateUserRequest, ActivateUserDTO>();
        CreateMap<ActivateUserResultDTO, ActivateUserResponse>();
    }
}
