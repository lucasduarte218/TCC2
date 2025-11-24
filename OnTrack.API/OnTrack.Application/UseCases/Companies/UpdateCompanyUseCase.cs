using Microsoft.EntityFrameworkCore;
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

public class UpdateCompanyUseCase(IDataContext dataContext, IUserContextService userContextService) : IUpdateCompanyUseCase
{
    public async Task<Result<UpdateCompanyResultDTO>> ExecuteAsync(long companyId, UpdateCompanyDTO updateCompanyDTO, CancellationToken cancellationToken)
    {
        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            UserContext userContext = userContextService.GetUserContext();

            if (userContext.Type == UserType.Courier)
                return Result<UpdateCompanyResultDTO>.Failure("Usuário courier não tem permissão para atualizar empresas", ResultErrorType.Unauthorized);

            if (userContext.Type == UserType.Merchant && userContext.CompanyId != companyId)
                return Result<UpdateCompanyResultDTO>.Failure("Usuário não autorizado a atualizar esta empresa", ResultErrorType.Unauthorized);

            Company? company = await dataContext.Get<Company>()
                                                .Include(c => c.Contract)
                                                .Where(c => c.CompanyId == companyId && c.DeletedAt == null)
                                                .FirstOrDefaultAsync(cancellationToken);

            if (company is null)
                return Result<UpdateCompanyResultDTO>.Failure("Empresa não encontrada", ResultErrorType.NotFound);

            if (updateCompanyDTO.Contract is not null)
            {
                var contractValidationResult = ValidateContractData(updateCompanyDTO.Contract);
                if (!contractValidationResult.IsSuccess)
                    return Result<UpdateCompanyResultDTO>.Failure(contractValidationResult.Message, contractValidationResult.ErrorType!.Value);

                Contract? contract = await dataContext.Get<Contract>()
                                                      .Where(c => c.CompanyId == companyId && c.DeletedAt == null)
                                                      .FirstOrDefaultAsync(cancellationToken);

                if (contract is null)
                    return Result<UpdateCompanyResultDTO>.Failure("Contrato não encontrado", ResultErrorType.NotFound);

                contract.BillingPeriod = updateCompanyDTO.Contract.BillingPeriod;
                contract.BillingType = updateCompanyDTO.Contract.BillingType;
                contract.FeeAmount = updateCompanyDTO.Contract.FeeAmount;

                SetContractBillingAnchors(contract, updateCompanyDTO.Contract);

                contract.UpdatedAt = DateTimeOffset.UtcNow;
                dataContext.Get<Contract>().Update(contract);
            }

            if (!string.IsNullOrEmpty(updateCompanyDTO.Name))
                company.Name = updateCompanyDTO.Name.SafeTrimAndTruncateOrEmpty(300);

            if (!string.IsNullOrEmpty(updateCompanyDTO.Cnpj))
                company.Cnpj = updateCompanyDTO.Cnpj.SafeTrimAndTruncateOrEmpty(25);

            if (!string.IsNullOrEmpty(updateCompanyDTO.Phone))
                company.Phone = updateCompanyDTO.Phone.SafeTrimAndTruncateOrEmpty(50);

            if (!string.IsNullOrEmpty(updateCompanyDTO.Email))
                company.Email = updateCompanyDTO.Email.SafeTrimAndTruncateOrEmpty(100);

            if (!string.IsNullOrEmpty(updateCompanyDTO.SocialMedia))
                company.SocialMedia = updateCompanyDTO.SocialMedia.SafeTrimAndTruncateOrEmpty(100);

            if (!string.IsNullOrEmpty(updateCompanyDTO.PixKey))
                company.PixKey = updateCompanyDTO.PixKey.SafeTrimAndTruncateOrEmpty(4000);

            if (updateCompanyDTO.Address is not null)
            {
                company.Address = new Address
                {
                    City = updateCompanyDTO.Address.City.SafeTrimAndTruncateOrEmpty(100),
                    Complement = updateCompanyDTO.Address.Complement.SafeTrimAndTruncateOrEmpty(100),
                    District = updateCompanyDTO.Address.District.SafeTrimAndTruncateOrEmpty(100),
                    Latitude = updateCompanyDTO.Address.Latitude,
                    Longitude = updateCompanyDTO.Address.Longitude,
                    Number = updateCompanyDTO.Address.Number.SafeTrimAndTruncateOrEmpty(20),
                    PostalCode = updateCompanyDTO.Address.PostalCode.SafeTrimAndTruncateOrEmpty(20),
                    Reference = updateCompanyDTO.Address.Reference.SafeTrimAndTruncateOrEmpty(200),
                    State = updateCompanyDTO.Address.State.SafeTrimAndTruncateOrEmpty(100),
                    Street = updateCompanyDTO.Address.Street.SafeTrimAndTruncateOrEmpty(100)
                };
            }
            
            dataContext.Get<Company>().Update(company);

            await dataContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            CreateContractResultDTO? contractDTO = company.Contract is null ? null : new CreateContractResultDTO
            {
                ContractId = company.Contract.ContractId,
                BillingPeriod = company.Contract.BillingPeriod,
                BillingType = company.Contract.BillingType,
                FeeAmount = company.Contract.FeeAmount,
                Status = company.Contract.Status
            };

            UpdateCompanyResultDTO result = new()
            {
                Name = company.Name,
                Cnpj = company.Cnpj,
                Phone = company.Phone,
                Email = company.Email,
                SocialMedia = company.SocialMedia,
                PixKey = company.PixKey,
                Address = updateCompanyDTO.Address,
                Contract = contractDTO
            };

            return Result<UpdateCompanyResultDTO>.Success("Empresa atualizada com sucesso", result);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<UpdateCompanyResultDTO>.Failure($"Erro interno ao atualizar empresa: {ex.Message}", ResultErrorType.BusinessError);
        }
    }

    private static Result ValidateContractData(CreateContractDTO contractDTO)
    {
        if (contractDTO.FeeAmount <= 0)
            return Result.Failure("O valor da taxa do contrato deve ser maior que zero", ResultErrorType.ValidationError);

        return contractDTO.BillingPeriod switch
        {
            BillingPeriod.Monthly when contractDTO.BillingAnchorDay.HasValue && (contractDTO.BillingAnchorDay.Value < 1 || contractDTO.BillingAnchorDay.Value > 31) =>
                Result.Failure("Para cobrança mensal, o dia âncora deve estar entre 1 e 31", ResultErrorType.ValidationError),
            
            BillingPeriod.Weekly when contractDTO.BillingAnchorWeekStart.HasValue && !Enum.IsDefined(typeof(DayOfWeek), contractDTO.BillingAnchorWeekStart.Value) =>
                Result.Failure("Para cobrança semanal, o dia da semana âncora deve ser válido", ResultErrorType.ValidationError),
            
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