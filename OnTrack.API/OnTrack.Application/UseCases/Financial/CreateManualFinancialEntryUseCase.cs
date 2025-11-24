using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Extensions;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Application.Interfaces.UseCases.Financial;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Financial;

public class CreateManualFinancialEntryUseCase(IDataContext dataContext,
                                               IUserContextService userContextService,
                                               IFinancialService financialService,
                                               ILogger<CreateManualFinancialEntryUseCase> logger) : ICreateManualFinancialEntryUseCase
{
    public async Task<Result<CreateManualFinancialEntryResultDTO>> ExecuteAsync(CreateManualFinancialEntryDTO createManualFinancialEntryDTO, CancellationToken cancellationToken)
    {
        UserContext userContext = userContextService.GetUserContext();


        if (userContext.Type is UserType.Courier or UserType.Merchant)
        {
            logger.LogWarning("User {UserId} with role {Role} is not allowed to create manual financial entries", userContext.UserId, userContext.Type);

            return Result<CreateManualFinancialEntryResultDTO>.Failure("Usuário não autorizado a criar lançamentos financeiros manuais",
                                                                       ResultErrorType.Unauthorized);
        }

        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            Result validationResult = await ValidateRequestAsync(createManualFinancialEntryDTO, cancellationToken);
            if (!validationResult.IsSuccess)
            {
                return Result<CreateManualFinancialEntryResultDTO>.Failure(validationResult.Message,
                                                                           validationResult.ErrorType ?? ResultErrorType.ValidationError);
            }

            Result directionValidationResult = ValidateSubtypeDirectionPolicy(createManualFinancialEntryDTO);
            if (!directionValidationResult.IsSuccess)
            {
                return Result<CreateManualFinancialEntryResultDTO>.Failure(directionValidationResult.Message,
                                                                           directionValidationResult.ErrorType ?? ResultErrorType.ValidationError);
            }

            // TODO: Call policy/limits abstraction (stub for now, always returns success)
            // In a future implementation, this would perform actual limit checks
            // var limitsResult = await financialPolicyService.CheckLimits(createManualFinancialEntryDTO, cancellationToken);
            // if (!limitsResult.IsSuccess)
            //    return limitsResult;

            // Determine status based on user role
            FinancialEntryStatus entryStatus = userContext.Type is UserType.Root or UserType.Admin
                ? FinancialEntryStatus.Confirmed
                : FinancialEntryStatus.Pending;

            // Aplicar SafeTrimAndTruncateOrEmpty para os campos de string
            string description = createManualFinancialEntryDTO.Description.SafeTrimAndTruncateOrEmpty(100);
            string notes = FormatNotes(
                createManualFinancialEntryDTO.Notes?.SafeTrimAndTruncateOrEmpty(800), // Deixando espaço para o formato
                createManualFinancialEntryDTO.TransactionReference?.SafeTrimAndTruncateOrEmpty(100),
                userContext
            );

            FinancialEntryDTO financialEntryDTO = new()
            {
                CompanyId = createManualFinancialEntryDTO.CompanyId,
                ContractId = createManualFinancialEntryDTO.ContractId,
                InvoiceId = null,
                OriginInvoiceId = null,
                Description = description,
                Amount = createManualFinancialEntryDTO.Amount,
                Type = createManualFinancialEntryDTO.Type,
                SubType = createManualFinancialEntryDTO.SubType,
                Status = entryStatus,
                Notes = notes.SafeTrimAndTruncateOrEmpty(1000) // Limitando o tamanho final conforme o banco
            };

            Result<FinancialEntry> registrationResult = await financialService.RegisterFinancialEntryAsync(financialEntryDTO, cancellationToken);

            if (!registrationResult.IsSuccess)
            {
                logger.LogError("Failed to register manual financial entry: {ErrorMessage}", registrationResult.Message);
                return Result<CreateManualFinancialEntryResultDTO>.Failure($"Erro ao registrar lançamento financeiro manual: {registrationResult.Message}",
                                                                           ResultErrorType.BusinessError);
            }

            await transaction.CommitAsync(cancellationToken);

            FinancialEntry entry = registrationResult.Data!;
            CreateManualFinancialEntryResultDTO resultDTO = new()
            {
                FinancialEntryId = entry.FinancialEntryId,
                CompanyId = entry.CompanyId,
                ContractId = entry.ContractId!.Value,
                SubType = entry.SubType,
                Type = entry.Type,
                Amount = entry.Amount,
                Status = entry.Status,
                Description = entry.Description,
                Notes = entry.Notes,
                TransactionReference = createManualFinancialEntryDTO.TransactionReference?.SafeTrimAndTruncateOrEmpty(100),
                CreatedAt = entry.CreatedAt
            };

            return Result<CreateManualFinancialEntryResultDTO>.Success("Lançamento financeiro manual criado com sucesso",
                                                                       resultDTO);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating manual financial entry");
            await transaction.RollbackAsync(cancellationToken);
            return Result<CreateManualFinancialEntryResultDTO>.Failure("Ocorreu um erro ao tentar criar um lançamento financeiro manual",
                                                                       ResultErrorType.BusinessError);
        }
    }

    private async Task<Result> ValidateRequestAsync(CreateManualFinancialEntryDTO dto, CancellationToken cancellationToken)
    {
        if (dto.CompanyId <= 0)
            return Result.Failure("ID da empresa inválido", ResultErrorType.ValidationError);

        if (dto.ContractId <= 0)
            return Result.Failure("ID do contrato inválido", ResultErrorType.ValidationError);
        if (dto.Amount <= 0)
            return Result.Failure("O valor deve ser maior que zero", ResultErrorType.ValidationError);

        if (decimal.Round(dto.Amount, 2) != dto.Amount)
            return Result.Failure("O valor pode ter no máximo 2 casas decimais", ResultErrorType.ValidationError);

        if (string.IsNullOrWhiteSpace(dto.Description) || dto.Description.Trim().Length < 4)
            return Result.Failure("A descrição é obrigatória e deve ter pelo menos 4 caracteres", ResultErrorType.ValidationError);

        Contract? contract = await dataContext.Get<Contract>()
                                              .Where(c => c.ContractId == dto.ContractId && c.CompanyId == dto.CompanyId && c.DeletedAt == null)
                                              .Where(c => c.DeletedAt == null)
                                              .FirstOrDefaultAsync(cancellationToken);

        if (contract == null)
            return Result.Failure("Contrato não encontrado ou não pertence à empresa especificada", ResultErrorType.ValidationError);

        // Check if contract is active
        // NOTE: We'll assume a contract is active if it's not deleted
        // If there's a specific IsActive method or property, that should be used instead
        if (contract.Status != ContractStatus.Active)
            return Result.Failure("O contrato não está ativo", ResultErrorType.ValidationError);

        // Validate that the subtype is allowed
        return dto.SubType is not (EntrySubType.Adjustment or EntrySubType.Discount or EntrySubType.Fees)
            ? Result.Failure("Subtipo inválido. Apenas Ajuste, Desconto ou Taxas/Juros são permitidos para lançamentos manuais", ResultErrorType.ValidationError)
            : Result.Success("Validação bem-sucedida");
    }

    private static Result ValidateSubtypeDirectionPolicy(CreateManualFinancialEntryDTO dto)
    {
        switch (dto.SubType)
        {
            case EntrySubType.Discount:
                dto.Type = EntryType.Credit;
                break;
            case EntrySubType.Fees:
                dto.Type = EntryType.Debit;
                break;
            case EntrySubType.Adjustment:
                dto.Type = dto.Type;
                break;
            default:
                return Result.Failure("Subtipo inválido. Apenas descontos, taxas e ajustes são permitidos para lançamentos manuais", ResultErrorType.ValidationError);
        }
        return Result.Success("Validação de direção bem-sucedida");
    }

    private static string FormatNotes(string? notes, string? referenceKey, UserContext userContext)
    {
        string formattedNotes = notes ?? string.Empty;
        string refKey = !string.IsNullOrWhiteSpace(referenceKey) ? $"REF={referenceKey};" : string.Empty;
        string actor = $"ACTOR={userContext.UserId}:{userContext.Type};";
        string timestamp = $"TS={DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm:ss};";
        string operation = "OP=ManualEntry;";

        return $"{refKey}{actor}{timestamp}{operation} {formattedNotes}".Trim();
    }
}