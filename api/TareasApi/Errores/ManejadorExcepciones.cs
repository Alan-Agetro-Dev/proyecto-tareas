using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TareasApi.Errores;

// Atrapa cualquier excepción que no se haya controlado en la API.
// Registra el detalle en la terminal y responde al cliente con un 500 sin datos internos.
public class ManejadorExcepciones : IExceptionHandler
{
    private readonly ILogger<ManejadorExcepciones> _logger;

    // El sistema de registro (logger) llega por inyección de dependencias
    public ManejadorExcepciones(ILogger<ManejadorExcepciones> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // El detalle completo (con la traza) se queda en la terminal, solo para el desarrollador
        _logger.LogError(
            exception,
            "Error no controlado en {Metodo} {Ruta}",
            httpContext.Request.Method,
            httpContext.Request.Path);

        // ProblemDetails es el formato estándar para describir errores en una API
        var problema = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Ocurrió un error en el servidor.",
            Detail = "Intenta de nuevo más tarde."
        };

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(problema, cancellationToken);

        return true; // true = ya manejé el error, no sigas buscando otro manejador
    }
}