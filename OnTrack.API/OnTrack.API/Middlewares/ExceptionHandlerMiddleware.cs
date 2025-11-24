using OnTrack.Infrastructure.ErrorHandling;
using System.Diagnostics;
using System.Net;

namespace OnTrack.API.Middlewares;

public class ExceptionHandlerMiddleware(RequestDelegate next, ActivitySource activitySource, IExceptionLogger exceptionLogger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        // Create a new activity for the exception
        using var activity = activitySource.StartActivity("ExceptionHandler", ActivityKind.Internal);

        // Record the exception details in the activity
        activity?.SetTag("exception.type", exception.GetType().FullName);
        activity?.SetTag("exception.message", exception.Message);
        activity?.SetTag("exception.stacktrace", exception.StackTrace);
        activity?.SetTag("http.request.path", context.Request.Path);
        activity?.SetTag("http.request.method", context.Request.Method);
        activity?.SetTag("http.response.status_code", context.Response.StatusCode);
        activity?.SetStatus(ActivityStatusCode.Error, exception.Message);

        var response = new
        {
            success = false,
            message = "Não foi possível processar sua solicitação. Tente novamente mais tarde.",
#if DEBUG
            error = new
            {
                message = exception.Message,
                stackTrace = exception.StackTrace
            }
#endif
        };

        await exceptionLogger.LogExceptionAsync(context, exception);

        await context.Response.WriteAsJsonAsync(response);
    }
}