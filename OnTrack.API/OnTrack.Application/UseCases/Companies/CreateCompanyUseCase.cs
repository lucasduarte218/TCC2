using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Application.Extensions;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Companies;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Companies;

public class CreateCompanyUseCase(IDataContext dataContext, IUserContextService userContextService) : ICreateCompanyUseCase
{
    public async Task<Result<CreateCompanyResultDTO>> ExecuteAsync(CreateCompanyDTO createCompanyDTO, CancellationToken cancellationToken)
    {
        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            UserContext userContext = userContextService.GetUserContext();

            if (userContext.Type == UserType.Courier)
                return Result<CreateCompanyResultDTO>.Failure("Usuário courier não tem permissão para criar empresas", ResultErrorType.Unauthorized);

            var validationResult = ValidateCreateCompanyData(createCompanyDTO);
            if (!validationResult.IsSuccess)
                return Result<CreateCompanyResultDTO>.Failure(validationResult.Message, validationResult.ErrorType!.Value);

            Company company = new()
            {
                Name = createCompanyDTO.Name.SafeTrimAndTruncateOrEmpty(300),
                Cnpj = createCompanyDTO.Cnpj.SafeTrimAndTruncateOrEmpty(25),
                Phone = createCompanyDTO.Phone.SafeTrimAndTruncateOrEmpty(50),
                Email = createCompanyDTO.Email.SafeTrimAndTruncateOrEmpty(100),
                SocialMedia = createCompanyDTO.SocialMedia.SafeTrimAndTruncateOrEmpty(100),
                PixKey = createCompanyDTO.PixKey.SafeTrimAndTruncateOrEmpty(4000),
                Address = createCompanyDTO.Address == null ? null : new Address
                {
                    City = createCompanyDTO.Address.City.SafeTrimAndTruncateOrEmpty(100),
                    Complement = createCompanyDTO.Address.Complement.SafeTrimAndTruncateOrEmpty(100),
                    District = createCompanyDTO.Address.District.SafeTrimAndTruncateOrEmpty(100),
                    Latitude = createCompanyDTO.Address.Latitude,
                    Longitude = createCompanyDTO.Address.Longitude,
                    Number = createCompanyDTO.Address.Number.SafeTrimAndTruncateOrEmpty(20),
                    PostalCode = createCompanyDTO.Address.PostalCode.SafeTrimAndTruncateOrEmpty(20),
                    Reference = createCompanyDTO.Address.Reference.SafeTrimAndTruncateOrEmpty(200),
                    State = createCompanyDTO.Address.State.SafeTrimAndTruncateOrEmpty(100),
                    Street = createCompanyDTO.Address.Street.SafeTrimAndTruncateOrEmpty(100)
                },
            };

            Contract contract = new()
            {
                Company = company,
                Status = ContractStatus.Active,
                BillingPeriod = createCompanyDTO.Contract.BillingPeriod,
                BillingType = createCompanyDTO.Contract.BillingType,
                BillingAnchorDay = createCompanyDTO.Contract.BillingAnchorDay,
                BillingAnchorWeekStart = createCompanyDTO.Contract.BillingAnchorWeekStart,
                FeeAmount = createCompanyDTO.Contract.FeeAmount,
            };

            SetContractBillingAnchors(contract, createCompanyDTO.Contract);

            CompanyBalance companyBalance = new()
            {
                Company = company,
                AccumulatedBalance = 0,
            };

            await dataContext.Get<Company>().AddAsync(company, cancellationToken);
            await dataContext.Get<Contract>().AddAsync(contract, cancellationToken);
            await dataContext.Get<CompanyBalance>().AddAsync(companyBalance, cancellationToken);

            await dataContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            CreateCompanyResultDTO result = new()
            {
                CompanyId = company.CompanyId,
                Name = company.Name,
                Cnpj = company.Cnpj,
                Phone = company.Phone,
                Email = company.Email,
                SocialMedia = company.SocialMedia,
                PixKey = company.PixKey,
                Address = createCompanyDTO.Address,
                Contract = new CreateContractResultDTO
                {
                    ContractId = contract.ContractId,
                    BillingPeriod = contract.BillingPeriod,
                    BillingType = contract.BillingType,
                    BillingAnchorDay = contract.BillingAnchorDay,
                    BillingAnchorWeekStart = contract.BillingAnchorWeekStart,
                    FeeAmount = contract.FeeAmount,
                    Status = contract.Status,
                }
            };

            return Result<CreateCompanyResultDTO>.Success("Empresa criada com sucesso", result);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<CreateCompanyResultDTO>.Failure($"Erro interno ao criar empresa", ResultErrorType.BusinessError);
        }
    }

    private static Result ValidateCreateCompanyData(CreateCompanyDTO createCompanyDTO)
    {
        if (string.IsNullOrWhiteSpace(createCompanyDTO.Name))
            return Result.Failure("O nome da empresa é obrigatório", ResultErrorType.ValidationError);

        return ValidateContractData(createCompanyDTO.Contract);
    }

    private static Result ValidateContractData(CreateContractDTO contractDTO)
    {
        if (contractDTO.FeeAmount <= 0)
            return Result.Failure("O valor da taxa do contrato deve ser maior que zero", ResultErrorType.ValidationError);

        return contractDTO.BillingPeriod switch
        {
            BillingPeriod.Monthly when contractDTO.BillingAnchorDay.HasValue && (contractDTO.BillingAnchorDay.Value < 1 || contractDTO.BillingAnchorDay.Value > 31) =>
                Result.Failure("Para cobrança mensal, o dia de cobrança deve estar entre 1 e 31", ResultErrorType.ValidationError),

            BillingPeriod.Weekly when contractDTO.BillingAnchorWeekStart.HasValue && !Enum.IsDefined(typeof(DayOfWeek), contractDTO.BillingAnchorWeekStart.Value) =>
                Result.Failure("Para cobrança semanal, o dia da cobrança semana deve ser válido", ResultErrorType.ValidationError),

            _ => Result.Success("Validação aprovada")
        };
    }

    private static void SetContractBillingAnchors(Contract contract, CreateContractDTO contractDTO)
    {
        switch (contractDTO.BillingPeriod)
        {
            case BillingPeriod.Monthly:
                contract.BillingAnchorDay = contractDTO.BillingAnchorDay ?? 1;
                contract.BillingAnchorWeekStart = null;
                break;

            case BillingPeriod.Weekly:
                contract.BillingAnchorWeekStart = contractDTO.BillingAnchorWeekStart ?? DayOfWeek.Monday;
                contract.BillingAnchorDay = null;
                break;

            case BillingPeriod.Daily:
            case BillingPeriod.Custom:
            default:
                if (contractDTO.BillingAnchorDay.HasValue)
                    contract.BillingAnchorDay = contractDTO.BillingAnchorDay.Value;
                if (contractDTO.BillingAnchorWeekStart.HasValue)
                    contract.BillingAnchorWeekStart = contractDTO.BillingAnchorWeekStart.Value;
                break;
        }
    }
}