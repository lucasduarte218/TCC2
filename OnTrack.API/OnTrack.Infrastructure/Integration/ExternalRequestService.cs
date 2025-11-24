using OnTrack.Application.Interfaces.Services;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using System.Diagnostics;
using System.Text.Json;

namespace OnTrack.Infrastructure.Integration;

public class ExternalRequestService(IDataContext dataContext, HttpClient httpClient) : IExternalRequestService
{
    private readonly JsonSerializerOptions _jsonSerializeOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public async Task<string> SendRequestAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        ExternalRequestLog log = new()
        {
            RequestMethod = request.Method.ToString(),
            RequestUrl = request.RequestUri?.ToString() ?? "",
            RequestBody = request.Content is not null ? await request.Content.ReadAsStringAsync(cancellationToken) : null,
            RequestTime = DateTimeOffset.UtcNow
        };

        Stopwatch stopwatch = Stopwatch.StartNew();

        try
        {
            HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
            stopwatch.Stop();
            log.ResponseStatus = response.StatusCode;
            try
            {
                log.ResponseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            }
            catch
            {
                response.EnsureSuccessStatusCode();
                throw;
            }
            log.RequestDuration = stopwatch.Elapsed;

            await dataContext.Get<ExternalRequestLog>().AddAsync(log, cancellationToken);
            await dataContext.SaveChangesAsync(cancellationToken);

            return log.ResponseBody;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            log.RequestError = ex.Message;
            log.RequestDuration = stopwatch.Elapsed;

            await dataContext.Get<ExternalRequestLog>().AddAsync(log, cancellationToken);
            await dataContext.SaveChangesAsync(cancellationToken);

            throw;
        }
    }
    public async Task<T?> SendRequestAndReadAsAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        string result = await SendRequestAsync(request, cancellationToken);
        return JsonSerializer.Deserialize<T>(result, _jsonSerializeOptions);
    }
}