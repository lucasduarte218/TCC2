using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;

namespace OnTrack.Application.Interfaces.UseCases.Financial;

public interface ICreateInvoiceUseCase
{
    Task<Result<CreateInvoiceResultDTO>> ExecuteAsync(CreateInvoiceDTO createInvoiceDTO, CancellationToken cancellationToken);
}