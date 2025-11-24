using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using OnTrack.Application.Repository;
using OnTrack.Infrastructure.ErrorHandling.Entities;

namespace OnTrack.Infrastructure.ErrorHandling;

public class DatabaseExceptionLogger(IServiceScopeFactory serviceScopeFactory) : IExceptionLogger
{
    public async Task LogExceptionAsync(HttpContext context, Exception exception)
    {
        try
        {
            using var scope = serviceScopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<IDataContext>();


            var exceptionLog = new ExceptionLog
            {
                Message = exception.Message,
                StackTrace = exception.StackTrace!,
                HResult = exception.HResult.ToString(),
                CreatedAt = DateTimeOffset.UtcNow
            };

            if (exception.InnerException != null)
            {
                var innerExceptionLog = new ExceptionLog
                {
                    Message = exception.InnerException.Message,
                    StackTrace = exception.InnerException.StackTrace!,
                    HResult = exception.InnerException.HResult.ToString(),
                    CreatedAt = DateTimeOffset.UtcNow
                };

                await dbContext.Get<ExceptionLog>().AddAsync(innerExceptionLog);
                await dbContext.SaveChangesAsync();

                exceptionLog.InnerExceptionExceptionLogId = innerExceptionLog.ExceptionLogId;
            }

            await dbContext.Get<ExceptionLog>().AddAsync(exceptionLog);
            await dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao registrar exceção no banco de dados: {ex.Message}");
        }
    }
}