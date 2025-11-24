using Microsoft.AspNetCore.Http;

namespace OnTrack.Infrastructure.ErrorHandling;

/// <summary>
/// Implementação da interface IExceptionLogger que envia notificações via webhook
/// </summary>
public class WebhookExceptionLogger(IHttpClientFactory httpClientFactory, string webhookUrl) : IExceptionLogger
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
    private readonly string _webhookUrl = webhookUrl ?? throw new ArgumentNullException(nameof(webhookUrl));

    /// <inheritdoc />
    public async Task LogExceptionAsync(HttpContext context, Exception exception)
    {
        var client = _httpClientFactory.CreateClient("WebhookClient");

        var payload = new
        {
            message = "An exception occurred in the application.",
            exceptionMessage = exception.Message,
            stackTrace = exception.StackTrace,
            requestPath = context.Request.Path,
            requestMethod = context.Request.Method
        };

        try
        {
            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(payload),
                System.Text.Encoding.UTF8,
                "application/json");

            await client.PostAsync(_webhookUrl, content);
        }
        catch (Exception ex)
        {
            // Log the exception or handle it as needed
            Console.WriteLine($"Failed to send webhook notification: {ex.Message}");
        }
    }
}