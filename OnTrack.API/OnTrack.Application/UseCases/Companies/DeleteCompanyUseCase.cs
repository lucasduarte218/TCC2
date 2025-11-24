using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Companies;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Companies;

public class DeleteCompanyUseCase(IDataContext dataContext, IUserContextService userContextService) : IDeleteCompanyUseCase
{
    public async Task<Result> ExecuteAsync(long companyId, CancellationToken cancellationToken)
    {
        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);
        
        try
        {
            UserContext userContext = userContextService.GetUserContext();

            if (userContext.Type == UserType.Courier)
                return Result.Failure("Usuário courier não tem permissão para deletar empresas", ResultErrorType.Unauthorized);

            if (userContext.Type == UserType.Merchant && userContext.CompanyId != companyId)
                return Result.Failure("Usuário não autorizado a deletar esta empresa", ResultErrorType.Unauthorized);

            Company? company = await dataContext.Get<Company>()
                                               .Where(c => c.CompanyId == companyId && c.DeletedAt == null)
                                               .FirstOrDefaultAsync(cancellationToken);

            if (company is null)
                return Result.Failure("Empresa não encontrada", ResultErrorType.NotFound);

            dataContext.Get<Company>().Remove(company);

            await dataContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success("Empresa deletada com sucesso");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure($"Erro interno ao deletar empresa: {ex.Message}", ResultErrorType.BusinessError);
        }
    }
}