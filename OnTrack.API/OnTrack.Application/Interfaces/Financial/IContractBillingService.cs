using OnTrack.Domain.Entities;

namespace OnTrack.Application.Interfaces.Financial;

public interface IContractBillingService
{
    Task HandleOrderCreatedAsync(Order order, Contract contract, CancellationToken cancellationToken = default);
    Task HandleOrderCreatedAsync(Order order, Contract contract, decimal customFeeAmount, CancellationToken cancellationToken = default);
}