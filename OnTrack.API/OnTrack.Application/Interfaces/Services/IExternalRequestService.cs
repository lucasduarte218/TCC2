namespace OnTrack.Application.Interfaces.Services;

public interface IExternalRequestService
{
    Task<string> SendRequestAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
    Task<T?> SendRequestAndReadAsAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken = default);
}