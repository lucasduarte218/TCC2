using Microsoft.Extensions.DependencyInjection;
using OnTrack.Infrastructure.ErrorHandling;

namespace OnTrack.Infrastructure;

public static class ErrorHandlingExtensions
{
    /// <summary>
    /// Adiciona o serviço de registro de exceções com logger via webhook
    /// </summary>
    /// <param name="services">A coleção de serviços</param>
    /// <param name="webhookUrl">A URL do webhook para notificação de exceções</param>
    /// <returns>A coleção de serviços atualizada</returns>
    public static IServiceCollection AddWebhookErrorHandling(this IServiceCollection services, string webhookUrl)
    {
        services.AddSingleton<IExceptionLogger>(provider =>
        {
            var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
            return new WebhookExceptionLogger(httpClientFactory, webhookUrl);
        });

        return services;
    }

    /// <summary>
    /// Adiciona o serviço de registro de exceções com logger que salva no banco de dados
    /// </summary>
    /// <param name="services">A coleção de serviços</param>
    /// <returns>A coleção de serviços atualizada</returns>
    public static IServiceCollection AddDatabaseErrorHandling(this IServiceCollection services)
    {
        services.AddSingleton<IExceptionLogger, DatabaseExceptionLogger>();

        return services;
    }
}