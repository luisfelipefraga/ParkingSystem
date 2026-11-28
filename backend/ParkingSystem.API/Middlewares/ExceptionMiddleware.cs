using ParkingSystem.Core.Exceptions;

namespace ParkingSystem.API.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
            when (!context.Response.HasStarted)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        int statusCode = exception switch
        {
            VehicleNotFoundException => 404,
            PriceTableNotFoundException => 404,
            VehicleAlreadyParkedException => 409,
            PriceTableOverlapException => 409,
            ArgumentException => 400,
            InvalidOperationException => 409,
            _ => 500
        };

        if (statusCode == 500)
        {
            _logger.LogError(
                exception,
                "Erro inesperado durante a requisição."
            );
        }

        string message = statusCode == 500
            ? "Ocorreu um erro interno no sistema."
            : exception.Message;

        context.Response.Clear();
        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsJsonAsync(new
        {
            statusCode,
            message
        });
    }
}