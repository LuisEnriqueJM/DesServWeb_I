using blog.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace blog.API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

        var problemDetails = new ProblemDetails
        {
            Instance = httpContext.Request.Path
        };

        switch (exception)
        {
            case ResourceNotFoundException notFoundException:
                problemDetails.Title = "Recurso no encontrado";
                problemDetails.Status = (int)HttpStatusCode.NotFound;
                problemDetails.Detail = notFoundException.Message;
                break;

            case DuplicateResourceException duplicateException:
                problemDetails.Title = "Recurso duplicado";
                problemDetails.Status = (int)HttpStatusCode.Conflict;
                problemDetails.Detail = duplicateException.Message;
                break;

            case BusinessException businessException:
                problemDetails.Title = "Error de negocio";
                problemDetails.Status = (int)HttpStatusCode.BadRequest;
                problemDetails.Detail = businessException.Message;
                break;

            case ArgumentException argumentException:
                problemDetails.Title = "Error de validación";
                problemDetails.Status = (int)HttpStatusCode.BadRequest;
                problemDetails.Detail = argumentException.Message;
                break;

            default:
                problemDetails.Title = "Error interno del servidor";
                problemDetails.Status = (int)HttpStatusCode.InternalServerError;
                problemDetails.Detail = "Ha ocurrido un error inesperado";
                break;
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
