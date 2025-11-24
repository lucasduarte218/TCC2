using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Financial;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Financial;

public class GetCompanyBalanceUseCase(IDataContext dataContext, IUserContextService userContextService) : IGetCompanyBalanceUseCase
{
    public async Task<Result<QueryCompanyBalanceResultDTO>> ExecuteAsync(long companyId, CancellationToken cancellationToken)
    {
        UserContext userContext = userContextService.GetUserContext();

        // Validar permissões do usuário
        switch (userContext.Type)
        {
            case UserType.Merchant:
                if (userContext.CompanyId is null)
                    return Result<QueryCompanyBalanceResultDTO>.Failure(
                        "Usuário merchant deve estar associado a uma empresa",
                        ResultErrorType.Unauthorized);

                if (companyId != userContext.CompanyId)
                    return Result<QueryCompanyBalanceResultDTO>.Failure(
                        "Usuário não autorizado a consultar saldo de outra empresa",
                        ResultErrorType.Unauthorized);
                break;

            case UserType.Courier:
                return Result<QueryCompanyBalanceResultDTO>.Failure(
                    "Usuário courier não tem permissão para acessar saldos de empresas",
                    ResultErrorType.Unauthorized);
        }

        IQueryable<CompanyBalance> balances = dataContext.Get<CompanyBalance>()
                                                         .Where(c => c.CompanyId == companyId && c.DeletedAt == null);

        IQueryable<FinancialEntry> financialEntries = dataContext.Get<FinancialEntry>()
                                                                 .Where(c => c.CompanyId == companyId && c.DeletedAt == null);



        var lastUpdate = await balances.Select(c => new { c.IsStale, c.UpdatedAt })
                                       .FirstOrDefaultAsync(cancellationToken);


        if (lastUpdate is null)
        {
            return Result<QueryCompanyBalanceResultDTO>.Failure($"Saldo da empresa {companyId} não encontrado", ResultErrorType.NotFound);
        }

        if (lastUpdate.UpdatedAt is not null)
        {
            bool updateBalance = lastUpdate.IsStale && (DateTimeOffset.UtcNow - lastUpdate.UpdatedAt.Value).TotalMinutes >= 15;

            if (updateBalance)
            {
                decimal newBalance = await financialEntries.Where(c => c.Status == FinancialEntryStatus.Confirmed || c.Status == FinancialEntryStatus.Invoiced)
                                                           .Select(c => c.Type == EntryType.Credit ? -c.Amount : c.Amount)
                                                           .SumAsync(cancellationToken);

                var balanceToUpdate = await balances.FirstOrDefaultAsync(cancellationToken);

                if (balanceToUpdate is not null)
                {
                    balanceToUpdate.AccumulatedBalance = newBalance;
                    balanceToUpdate.IsStale = false;
                    await dataContext.SaveChangesAsync(cancellationToken);
                }
            }
        }

        // Buscar o saldo da empresa
        var result = await (from cb in balances
                            join c in dataContext.Get<Company>() on cb.CompanyId equals c.CompanyId
                            select new
                            {
                                CompanyBalance = cb,
                                Company = c
                            })
                            .GroupJoin(financialEntries,
                                cb => cb.CompanyBalance.CompanyId,
                                fe => fe.CompanyId,
                                (cb, entries) => new
                                {
                                    cb.CompanyBalance,
                                    cb.Company,
                                    Entries = entries
                                })
                            .Select(x => new QueryCompanyBalanceResultDTO
                            {
                                CompanyBalanceId = x.CompanyBalance.CompanyBalanceId,
                                CompanyId = x.CompanyBalance.CompanyId,
                                AccumulatedBalance = x.CompanyBalance.AccumulatedBalance,
                                CreatedAt = x.CompanyBalance.CreatedAt,
                                UpdatedAt = x.CompanyBalance.UpdatedAt,
                                IsStale = x.CompanyBalance.IsStale,
                                Company = new GetCompanyResultDTO
                                {
                                    CompanyId = x.Company.CompanyId,
                                    Name = x.Company.Name,
                                    Cnpj = x.Company.Cnpj,
                                    Email = x.Company.Email,
                                    Phone = x.Company.Phone,
                                    PixKey = x.Company.PixKey,
                                    SocialMedia = x.Company.SocialMedia
                                },
                                TotalEntries = x.Entries.Count(),
                                TotalDebits = x.Entries.Where(e => e.Type == EntryType.Debit).Sum(e => e.Amount),
                                TotalCredits = x.Entries.Where(e => e.Type == EntryType.Credit).Sum(e => e.Amount),
                                LastTransactionDate = x.Entries.Any() ? x.Entries.Max(e => e.CreatedAt) : null
                            })
                            .AsNoTracking()
                            .FirstOrDefaultAsync(cancellationToken);

        if (result is null)
            return Result<QueryCompanyBalanceResultDTO>.Failure($"Saldo da empresa {companyId} não encontrado", ResultErrorType.NotFound);

        return Result<QueryCompanyBalanceResultDTO>.Success($"Saldo da empresa {companyId} obtido com sucesso", result);
    }
}
