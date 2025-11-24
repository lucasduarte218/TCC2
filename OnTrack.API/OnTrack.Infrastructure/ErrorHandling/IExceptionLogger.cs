using Microsoft.AspNetCore.Http;

namespace OnTrack.Infrastructure.ErrorHandling;

/// <summary>
/// Abstração para registro de exceções na aplicação
/// </summary>
public interface IExceptionLogger
{
    /// <summary>
    /// Registra uma exceção ocorrida na aplicação
    /// </summary>
    /// <param name="context">O contexto HTTP onde a exceção ocorreu</param>
    /// <param name="exception">A exceção ocorrida</param>
    Task LogExceptionAsync(HttpContext context, Exception exception);
}