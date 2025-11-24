using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities.Address;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Extensions;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Services;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.ValueObjects;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace OnTrack.Application.Services;

public class UserService(IDataContext dataContext,
                         IUserContextService userContextService,
                         IPasswordHasher<User> passwordHasher) : IUsersService
{

    public async Task<UpdateUserResultDTO> UpdateAsync(string username, UpdateUserDTO updateUserDTO, CancellationToken cancellationToken)
    {
        IDataSet<User> userRepository = dataContext.Get<User>();

        User user = await userRepository.Where(u => u.DeletedAt == null)
                                        .Where(u => u.Username == username)
                                        .FirstOrDefaultAsync(cancellationToken)
                                        ?? throw new InvalidOperationException($"Não foi encontrado nenhum usuário com username '{updateUserDTO.Username}'");

        if (!string.IsNullOrWhiteSpace(updateUserDTO.Name))
            user.Name = updateUserDTO.Name.SafeTrimAndTruncateOrEmpty(300);


        if (!string.IsNullOrWhiteSpace(updateUserDTO.Email))
            user.Email = updateUserDTO.Email.SafeTrimAndTruncateOrEmpty(100);


        if (!string.IsNullOrWhiteSpace(updateUserDTO.Username))
            user.Username = updateUserDTO.Username.SafeTrimAndTruncateOrEmpty(64);


        if (!string.IsNullOrWhiteSpace(updateUserDTO.Phone))
            user.Phone = updateUserDTO.Phone.SafeTrimAndTruncateOrEmpty(50);


        if (updateUserDTO.CompanyId is not null && updateUserDTO.CompanyId != default)
            user.CompanyId = updateUserDTO.CompanyId;

        if (updateUserDTO.Address is not null)
        {
            user.Address = new Address()
            {
                PostalCode = updateUserDTO.Address.PostalCode.SafeTrimAndTruncateOrEmpty(20),
                City = updateUserDTO.Address.City.SafeTrimAndTruncateOrEmpty(100),
                State = updateUserDTO.Address.State.SafeTrimAndTruncateOrEmpty(100),
                District = updateUserDTO.Address.District.SafeTrimAndTruncateOrEmpty(100),
                Street = updateUserDTO.Address.Street.SafeTrimAndTruncateOrEmpty(100),
                Number = updateUserDTO.Address.Number.SafeTrimAndTruncateOrEmpty(20),
                Complement = updateUserDTO.Address.Complement.SafeTrimAndTruncateOrEmpty(100),
                Reference = updateUserDTO.Address.Reference.SafeTrimAndTruncateOrEmpty(200),
                Latitude = updateUserDTO.Address.Latitude,
                Longitude = updateUserDTO.Address.Longitude,
            };
        }


        await dataContext.SaveChangesAsync(cancellationToken);

        return new()
        {
            Name = updateUserDTO.Name,
            Email = updateUserDTO.Email,
            Phone = updateUserDTO.Phone,
            Username = updateUserDTO.Username,
        };
    }

    public async Task<GetItemsQueryResultDTO<GetUserResultDTO>> QueryAsync(QueryUsersDTO getUsersDTO, CancellationToken cancellationToken)
    {
        IQueryable<User> query = dataContext.Get<User>()
                                            .AsNoTracking()
                                            .Where(u => u.DeletedAt == null);

        UserContext userContext = userContextService.GetUserContext();

        long? companyId = userContext.CompanyId ?? getUsersDTO.CompanyId;

        if (companyId is not null)
        {
            query = query.Where(u => u.CompanyId == companyId);
        }

        if (!string.IsNullOrWhiteSpace(getUsersDTO.QueryTerm))
        {
            query = query.Where(u => u.Name.Contains(getUsersDTO.QueryTerm) || u.Username.Contains(getUsersDTO.QueryTerm));
        }

        if (getUsersDTO.UserTypes.Count > 0)
        {
            query = query.Where(u => getUsersDTO.UserTypes.Contains(u.Type));
        }

        query = ApplySorting(query, getUsersDTO);

        List<GetUserResultDTO> list = await query
                                               .Select(u => new GetUserResultDTO
                                               {
                                                   UserId = u.UserId,
                                                   Name = u.Name,
                                                   Type = u.Type,
                                                   Username = u.Username,
                                                   Email = u.Email,
                                                   Company = u.Company == null ? null : new()
                                                   {
                                                       CompanyId = u.Company.CompanyId,
                                                       Name = u.Company.Name
                                                   },
                                                   Status = u.Status
                                               })
                                               .Skip(getUsersDTO.Offset)
                                               .Take(getUsersDTO.Limit)
                                               .ToListAsync(cancellationToken);

        return new()
        {
            Results = list,
            Limit = getUsersDTO.Limit,
            Offset = getUsersDTO.Offset,
            TotalItems = await query.CountAsync(cancellationToken)
        };
    }

    public async Task<GetUserResultDTO> GetAsync(string username, CancellationToken cancellationToken)
    {
        GetUserResultDTO user = await dataContext.Get<User>()
                                                 .Where(u => u.Username == username && u.DeletedAt == null)
                                                 .Select(u => new GetUserResultDTO()
                                                 {
                                                     Name = u.Name,
                                                     Type = u.Type,
                                                     Username = u.Username,
                                                     Email = u.Email,
                                                     Phone = u.Phone,
                                                     Status = u.Status,
                                                     Company = u.Company == null ? null : new GetCompanyResultDTO
                                                     {
                                                         CompanyId = u.Company!.CompanyId,
                                                         Name = u.Company!.Name,
                                                         Cnpj = u.Company!.Cnpj,
                                                     },
                                                     Address = u.Address == null ? null : new AddressDTO
                                                     {
                                                         City = u.Address.City,
                                                         Complement = u.Address.Complement,
                                                         District = u.Address.District,
                                                         Latitude = u.Address.Latitude,
                                                         Longitude = u.Address.Longitude,
                                                         Number = u.Address.Number,
                                                         PostalCode = u.Address.PostalCode,
                                                         Reference = u.Address.Reference,
                                                         State = u.Address.State,
                                                         Street = u.Address.Street
                                                     },
                                                     CreatedAt = u.CreatedAt,
                                                 })
                                                 .AsNoTracking()
                                                 .FirstOrDefaultAsync(cancellationToken)
                                                 ?? throw new Exception("Usuário não encontrado");

        return user;

    }

    public async Task DeleteAsync(string username, CancellationToken cancellationToken)
    {
        IDataSet<User> userRepository = dataContext.Get<User>();

        User user = await userRepository.Where(u => u.Username == username)
                                        .Where(u => u.DeletedAt == null)
                                        .FirstOrDefaultAsync(cancellationToken)
                                        ?? throw new Exception();

        userRepository.Remove(user);

        await dataContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<CheckUsernameAvailabilityResultDTO> CheckUsernameAvailability(CheckUsernameAvailabilityDTO dto, CancellationToken cancellationToken)
    {
        string normalizedUsername = NormalizeUsername(dto.Username);
        if (!IsValidUsername(normalizedUsername))
        {
            return new CheckUsernameAvailabilityResultDTO()
            {
                IsAvailable = false,
            };
        }

        IDataSet<User> userRepository = dataContext.Get<User>();

        bool isAvailable = !await userRepository.AnyAsync(u => u.Username == dto.Username, cancellationToken);

        return new CheckUsernameAvailabilityResultDTO
        {
            IsAvailable = isAvailable
        };
    }

    private static IQueryable<User> ApplySorting(IQueryable<User> query, QueryUsersDTO getUsersDTO)
    {
        string? sortBy = getUsersDTO.SortBy?.ToLower();
        bool isDescending = getUsersDTO.SortDirection == System.ComponentModel.ListSortDirection.Descending;

        query = sortBy switch
        {
            "username" => isDescending ? query.OrderByDescending(u => u.Username) : query.OrderBy(u => u.Username),
            "name" => isDescending ? query.OrderByDescending(u => u.Name) : query.OrderBy(u => u.Name),
            "company" => (isDescending ? query.OrderByDescending(c => c.Company.Name) : query.OrderBy(u => u.Company.Name)).ThenBy(c => c.CompanyId),
            "type" => isDescending ? query.OrderByDescending(u => u.Type) : query.OrderBy(u => u.Type),
            "status" => isDescending ? query.OrderByDescending(u => u.Status) : query.OrderBy(u => u.Status),
            _ => query.OrderBy(u => u.UserId),
        };

        return query;
    }

    public static bool IsValidUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return false;

        // Comprimento mínimo e máximo
        if (username.Length < 3 || username.Length > 20)
            return false;

        // Regex para validar caracteres permitidos
        Regex regex = new(@"^[a-zA-Z0-9._]+$");
        if (!regex.IsMatch(username))
            return false;

        // Não pode começar ou terminar com símbolos
        if (username.StartsWith('.') || username.StartsWith('_') ||
            username.EndsWith('.') || username.EndsWith('_'))
            return false;

        return true;
    }

    private static string NormalizeUsername(string username)
    {
        // Remover acentos
        var normalized = username.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalized)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString()
            .Normalize(NormalizationForm.FormC)
            .ToLower(); // Converter para minúsculas
    }
}