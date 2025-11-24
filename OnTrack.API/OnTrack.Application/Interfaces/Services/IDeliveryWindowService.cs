using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Entities.Queries;

namespace OnTrack.Application.Interfaces.Services;

public interface IDeliveryWindowService
{
    Task CreateAsync(CreateDeliveryWindowRequestDTO createDeliveryWindowRequestDTO, CancellationToken cancellationToken);
    //Task<GetDeliveryWindowResultDTO> GetAsync(long id, CancellationToken cancellationToken);
    //Task UpdateAsync(DeliveryWindowUpdateRequestDTO deliveryWindowCreateRequestDTO, CancellationToken cancellationToken);
    //Task<DeliveryWindowStartResponseDTO> StartAsync(long id, CancellationToken cancellationToken);
    //Task<GetItemsQueryResultDTO<GetDeliveryWindowResultDTO>> GetDeliveryWindowsAsync(GetDeliveryWindowQueryDTO getDeliveryWindowQuery, CancellationToken cancellationToken);
    //Task DeleteAsync(long deliveryWindowId, CancellationToken cancellationToken);
    Task<GetItemsQueryResultDTO<QueryDeliveryWindowsResultDTO>> QueryAsync(QueryDeliveryWindowsDTO queryDeliveryWindowsDTO, CancellationToken cancellationToken);
}