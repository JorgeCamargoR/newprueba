using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApiTest.Excepciones;

namespace WebApiTest.Middleware;

/// <summary>
/// Convierte las excepciones no controladas en respuestas ProblemDetails
/// con un código HTTP coherente. Los detalles internos solo se registran en el log.
/// </summary>
public class ManejadorErroresGlobal : IExceptionHandler
{
    private readonly ILogger<ManejadorErroresGlobal> _logger;
    private readonly IProblemDetailsService _problemDetails;

    public ManejadorErroresGlobal(ILogger<ManejadorErroresGlobal> logger,
                                  IProblemDetailsService problemDetails)
    {
        _logger = logger;
        _problemDetails = problemDetails;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion,
                                                CancellationToken ct)
    {
        ProblemDetails problema = excepcion switch
        {
            DocumentoDuplicadoException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title  = "Documento duplicado",
                Detail = excepcion.Message
            },

            ValidacionNegocioException v => new ValidationProblemDetails(
                new Dictionary<string, string[]> { [v.Campo] = new[] { v.Message } })
            {
                Status = StatusCodes.Status400BadRequest,
                Title  = "Datos inválidos"
            },

            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title  = "Error interno del servidor",
                Detail = "Ocurrió un error inesperado. Intente más tarde."
            }
        };

        if (problema.Status == StatusCodes.Status500InternalServerError)
            _logger.LogError(excepcion, "Error no controlado en {Metodo} {Ruta}",
                             contexto.Request.Method, contexto.Request.Path);

        contexto.Response.StatusCode = problema.Status!.Value;

        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext    = contexto,
            ProblemDetails = problema,
            Exception      = excepcion
        });
    }
}