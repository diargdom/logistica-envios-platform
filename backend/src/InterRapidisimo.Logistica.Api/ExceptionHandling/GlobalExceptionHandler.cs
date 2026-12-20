using FluentValidation;
using InterRapidisimo.Logistica.Dominio.Exceptions;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace InterRapidisimo.Logistica.Api.ExceptionHandling;

/// <summary>
/// Manejador global de excepciones conforme a RFC 7807 (ProblemDetails).
/// </summary>
public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ICorsService corsService,
    ICorsPolicyProvider corsPolicyProvider,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        (int statusCode, string title, string detail, IDictionary<string, object?>? extensions) = exception switch
        {
            ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                "Error de validación de entrada",
                "Uno o más campos de la solicitud no cumplen con las reglas de formato o obligatoriedad.",
                new Dictionary<string, object?>
                {
                    ["errors"] = validationEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray())
                }),

            DomainException domainEx => (
                StatusCodes.Status422UnprocessableEntity,
                "Regla de negocio incumplida",
                domainEx.Message,
                new Dictionary<string, object?> { ["errorCode"] = domainEx.Code }),

            UnauthorizedAccessException unauthorizedEx => (
                StatusCodes.Status401Unauthorized,
                "No autorizado",
                unauthorizedEx.Message,
                null),

            KeyNotFoundException notFoundEx => (
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                notFoundEx.Message,
                null),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                "Ocurrió un error inesperado al procesar la solicitud.",
                null)
        };

        if (statusCode >= 500)
        {
            logger.LogError(exception, "Error no controlado en {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning("Excepción controlada ({StatusCode}) en {Method} {Path}: {Message}",
                statusCode, httpContext.Request.Method, httpContext.Request.Path, exception.Message);
        }

        // ExceptionHandlerMiddleware limpia los headers al capturar la excepción;
        // re-aplicamos la política CORS oficial para que el navegador lea el ProblemDetails (400/401/422/500).
        CorsPolicy? corsPolicy = await corsPolicyProvider.GetPolicyAsync(httpContext, "FrontendPolicy");
        if (corsPolicy is not null)
        {
            CorsResult corsResult = corsService.EvaluatePolicy(httpContext, corsPolicy);
            corsService.ApplyResult(corsResult, httpContext.Response);
        }

        ProblemDetails problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path,
            Type = $"https://httpstatuses.com/{statusCode}"
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (extensions is not null)
        {
            foreach (KeyValuePair<string, object?> kvp in extensions)
            {
                problemDetails.Extensions[kvp.Key] = kvp.Value;
            }
        }

        httpContext.Response.StatusCode = statusCode;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }
}
