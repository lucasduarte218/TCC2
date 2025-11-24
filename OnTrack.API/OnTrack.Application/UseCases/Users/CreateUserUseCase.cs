using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Extensions;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Messaging;
using OnTrack.Application.Interfaces.UseCases.Users;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Users;

public class CreateUserUseCase(IDataContext dataContext,
                               IUserContextService userContextService,
                               IUserEmailService userEmailService) : ICreateUserUseCase
{
    public async Task<Result<CreateUserResultDTO>> ExecuteAsync(CreateUserDTO createUserDTO, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(createUserDTO.Username))
            return Result<CreateUserResultDTO>.Failure("O nome de usuário não pode ser vazio", ResultErrorType.BusinessError);

        string username = createUserDTO.Username.Trim().ToLower();

        if (username.Length < 3 || username.Length > 20)
            return Result<CreateUserResultDTO>.Failure("O nome de usuário deve ter entre 3 e 20 caracteres", ResultErrorType.BusinessError);

        // The username can only contains letters, numbers and dots. Also, set to lower case.
        if (!username.All(c => char.IsLetterOrDigit(c) || c == '.'))
            return Result<CreateUserResultDTO>.Failure("O nome de usuário só pode conter letras, números e pontos", ResultErrorType.BusinessError);

        // The username must start with a letter and can only contain letters, numbers and dots.
        if (!char.IsLetter(username[0]))
            return Result<CreateUserResultDTO>.Failure("O nome de usuário deve começar com uma letra", ResultErrorType.BusinessError);

        if (!CanCurrentUserCreateUser(createUserDTO))
        {
            return Result<CreateUserResultDTO>.Failure("O usuário atual não tem permissão para criar este tipo de usuário", ResultErrorType.BusinessError);
        }

        IDataSet<User> userRepository = dataContext.Get<User>();
        IDataSet<Company> companyRepository = dataContext.Get<Company>();

        bool userAlreadyExists = await userRepository.Where(u => u.DeletedAt == null)
                                                     .Where(u => u.Username == username)
                                                     .AnyAsync(cancellationToken);

        if (userAlreadyExists)
            return Result<CreateUserResultDTO>.Failure($"O usuário '{username}' não está disponível para uso, tente usar outro usuário", ResultErrorType.BusinessError);

        if (createUserDTO.CompanyId is not null)
        {
            bool companyExists = await companyRepository.AnyAsync(c => c.DeletedAt == null && c.CompanyId == createUserDTO.CompanyId, cancellationToken);

            if (!companyExists)
                return Result<CreateUserResultDTO>.Failure($"Não existe empresa com CompanyId '{createUserDTO.CompanyId}'", ResultErrorType.BusinessError);
        }

        User user = new()
        {
            Name = createUserDTO.Name.SafeTrimAndTruncateOrEmpty(300),
            Type = createUserDTO.Type,
            Username = username.SafeTrimAndTruncateOrEmpty(64),
            Email = createUserDTO.Email.SafeTrimAndTruncateOrEmpty(100),
            Phone = createUserDTO.Phone.SafeTrimAndTruncateOrEmpty(50),
            Status = UserStatus.WaitingActivation,
            CompanyId = createUserDTO.CompanyId,
        };

        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        await userRepository.AddAsync(user, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        await userEmailService.SendActivationEmailAsync(user, user.Email, cancellationToken);

        CreateUserResultDTO result = new()
        {
            Name = user.Name,
            Email = user.Email,
            Username = user.Username,
            Type = user.Type,
            Phone = user.Phone,
        };

        await transaction.CommitAsync(cancellationToken);

        return Result<CreateUserResultDTO>.Success("Usuário criado com sucesso", result);
    }

    private bool CanCurrentUserCreateUser(CreateUserDTO createUserDTO)
    {
        UserContext userContext = userContextService.GetUserContext();

        switch (userContext.Type)
        {
            case UserType.Root:
                return createUserDTO.Type != UserType.Root; // Root users can create any user except root.

            case UserType.Admin:
                return createUserDTO.Type != UserType.Root; // Admin users can create any user except root.

            case UserType.Operator:
                return createUserDTO.Type is not UserType.Root and not UserType.Admin;

            case UserType.Courier:
                return false;

            case UserType.Merchant:
                if (createUserDTO.Type == UserType.Courier)
                {
                    createUserDTO.CompanyId = userContext.CompanyId;
                    return true;
                }
                break;
        }

        return false;
    }
}