using OnTrack.API.Entities.Users;
using OnTrack.Application.Entities.Address;
using OnTrack.Application.Entities.Users;
using OnTrack.Domain.Enums;
using OnTrack.Domain.Extensions;
using OnTrack.Domain.Utils;

namespace OnTrack.API.Mappers;

public static class UserMapper
{
    public static UpdateUserDTO ToDTO(this UpdateUserRequest request)
    {
        return new()
        {
            Email = request.Email,
            Name = request.Name,
            Phone = request.Phone.FilterOnlyDigits(),
            CompanyId = request.CompanyId,
            Address = request.Address == null ? null : new AddressDTO
            {
                City = request.Address.City,
                Complement = request.Address.Complement,
                District = request.Address.District,
                Latitude = request.Address.Latitude,
                Longitude = request.Address.Longitude,
                Number = request.Address.Number,
                PostalCode = request.Address.PostalCode,
                Reference = request.Address.Reference,
                State = request.Address.State,
                Street = request.Address.Street
            },
        };
    }

    public static UpdateUserResponse ToResponse(this UpdateUserResultDTO response)
    {
        return new()
        {
            Name = response.Name,
            Email = response.Email,
            Phone = response.Phone,
        };
    }

    public static GetUserResponse ToResponse(this GetUserResultDTO dto)
    {
        return new()
        {
            UserId = dto.UserId,
            Name = dto.Name,
            Type = dto.Type,
            Username = dto.Username,
            Email = dto.Email,
            Phone = dto.Phone,
            Company = dto.Company?.ToResponse(),
            Status = dto.Status,
            CreatedAt = dto.CreatedAt,
            Address = dto.Address == null ? null : new AddressDTO
            {
                City = dto.Address.City,
                Complement = dto.Address.Complement,
                District = dto.Address.District,
                Latitude = dto.Address.Latitude,
                Longitude = dto.Address.Longitude,
                Number = dto.Address.Number,
                PostalCode = dto.Address.PostalCode,
                Reference = dto.Address.Reference,
                State = dto.Address.State,
                Street = dto.Address.Street
            },
        };
    }

    public static QueryUsersDTO ToDTO(this GetUsersRequest request)
    {
        return new()
        {
            CompanyId = request.CompanyId,
            Offset = request.Offset,
            Limit = request.Limit,
            QueryTerm = request.QueryTerm,
            UserTypes = request.Type.TryParseAsEnum<UserType>(out var result) ? [.. result] : [],
            SortBy = request.SortBy,
            SortDirection = request.GetSortDirectionFromRequest(),
        };
    }

    public static CheckUsernameAvailabilityDTO ToDTO(this CheckUsernameAvailabilityRequest request)
    {
        return new CheckUsernameAvailabilityDTO
        {
            Username = request.Username,
            FullName = request.FullName
        };
    }

    public static CheckUsernameAvailabilityResponse ToResponse(this CheckUsernameAvailabilityResultDTO result)
    {
        return new CheckUsernameAvailabilityResponse
        {
            IsAvailable = result.IsAvailable,
            Suggestions = result.Suggestions
        };
    }
}