using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Address;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Companies;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Companies;

public class GetCompanyUseCase(IDataContext dataContext, IUserContextService userContextService) : IGetCompanyUseCase
{
    public async Task<Result<GetCompanyResultDTO>> ExecuteAsync(long companyId, CancellationToken cancellationToken)
    {
        try
        {
            UserContext userContext = userContextService.GetUserContext();

            if (userContext.Type == UserType.Merchant && userContext.CompanyId != companyId)
                return Result<GetCompanyResultDTO>.Failure("Usuário não autorizado a visualizar esta empresa", ResultErrorType.Unauthorized);

            if (userContext.Type == UserType.Courier)
                return Result<GetCompanyResultDTO>.Failure("Seu tipo de usuário não tem permissão para consultar empresas", ResultErrorType.Unauthorized);

            GetCompanyResultDTO? company = await dataContext.Get<Company>()
                .Where(c => c.CompanyId == companyId && c.DeletedAt == null)
                .Select(c => new GetCompanyResultDTO
                {
                    CompanyId = c.CompanyId,
                    Name = c.Name,
                    SocialMedia = c.SocialMedia,
                    Cnpj = c.Cnpj,
                    Email = c.Email,
                    Phone = c.Phone,
                    PixKey = c.PixKey,
                    Address = c.Address == null ? null : new AddressDTO
                    {
                        City = c.Address.City,
                        Complement = c.Address.Complement,
                        District = c.Address.District,
                        Latitude = c.Address.Latitude,
                        Longitude = c.Address.Longitude,
                        Number = c.Address.Number,
                        PostalCode = c.Address.PostalCode,
                        Reference = c.Address.Reference,
                        State = c.Address.State,
                        Street = c.Address.Street
                    },
                    Contract = c.Contract == null || c.Contract.DeletedAt != null
                        ? null
                        : new GetContractResultDTO
                        {
                            ContractId = c.Contract.ContractId,
                            Status = c.Contract.Status,
                            BillingPeriod = c.Contract.BillingPeriod,
                            BillingType = c.Contract.BillingType,
                            BillingAnchorDay = c.Contract.BillingAnchorDay,
                            BillingAnchorWeekStart = c.Contract.BillingAnchorWeekStart,
                            CompanyId = c.Contract.CompanyId,
                            FeeAmount = c.Contract.FeeAmount,
                            CreatedAt = c.Contract.CreatedAt,
                            UpdatedAt = c.Contract.UpdatedAt,
                        }
                })
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            if (company is null)
                return Result<GetCompanyResultDTO>.Failure("Empresa não encontrada", ResultErrorType.NotFound);

            return Result<GetCompanyResultDTO>.Success("Empresa encontrada com sucesso", company);
        }
        catch (Exception ex)
        {
            return Result<GetCompanyResultDTO>.Failure($"Erro interno ao buscar empresa: {ex.Message}", ResultErrorType.BusinessError);
        }
    }
}