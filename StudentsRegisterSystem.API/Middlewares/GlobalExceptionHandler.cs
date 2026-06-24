using Microsoft.AspNetCore.Diagnostics;
using StudentsRegisterSystem.API.Models;

namespace StudentsRegisterSystem.API.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,Exception exception,CancellationToken cancellationToken)
    {
        _logger.LogError(exception,"Error. Path: {Path}, Message: {Message}", httpContext.Request.Path,exception.Message);

        var response = new ErrorResponse
        {
            StatusCode = StatusCodes.Status500InternalServerError,   
            Message = "Server error"  
        };

        httpContext.Response.StatusCode = response.StatusCode;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}