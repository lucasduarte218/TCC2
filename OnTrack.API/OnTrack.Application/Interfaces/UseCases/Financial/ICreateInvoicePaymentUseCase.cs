using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;

namespace OnTrack.Application.Interfaces.UseCases.Financial;

public interface ICreateInvoicePaymentUseCase
{
    Task<Result<CreateInvoicePaymentResultDTO>> ExecuteAsync(CreateInvoicePaymentDTO createInvoicePaymentDTO, CancellationToken cancellationToken);
}