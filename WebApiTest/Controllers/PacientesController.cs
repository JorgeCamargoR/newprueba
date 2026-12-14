using Microsoft.AspNetCore.Mvc;
using WebApiTest.Dtos;
using WebApiTest.Services;

namespace WebApiTest.Controllers;

/// <summary>
/// Gestión de pacientes del hospital.
/// </summary>
[ApiController]
[Route("api/pacientes")]
[Produces("application/json")]
public class PacientesController : ControllerBase
{
    private readonly IPacienteService _servicio;

    public PacientesController(IPacienteService servicio) => _servicio = servicio;

    /// <summary>Obtiene todos los pacientes.</summary>
    /// <response code="200">Lista de pacientes ordenada por nombre.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PacienteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<PacienteResponse>>> ObtenerTodos(CancellationToken ct)
    {
        return Ok(await _servicio.ObtenerTodosAsync(ct));
    }

    /// <summary>Obtiene un paciente por su id.</summary>
    /// <param name="id">Id del paciente.</param>
    /// <response code="200">Paciente encontrado.</response>
    /// <response code="404">No existe un paciente con ese id.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PacienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PacienteResponse>> ObtenerPorId(int id, CancellationToken ct)
    {
        var paciente = await _servicio.ObtenerPorIdAsync(id, ct);
        return paciente is null ? NoEncontrado(id) : Ok(paciente);
    }

    /// <summary>Crea un paciente.</summary>
    /// <response code="201">Paciente creado. La cabecera Location apunta al nuevo recurso.</response>
    /// <response code="400">Datos inválidos.</response>
    /// <response code="409">Ya existe un paciente con ese tipo y número de documento.</response>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(PacienteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PacienteResponse>> Crear([FromBody] PacienteRequest request,
                                                            CancellationToken ct)
    {
        // [ApiController] ya devolvió 400 si las validaciones del DTO fallaron.
        var creado = await _servicio.CrearAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    /// <summary>Actualiza un paciente existente.</summary>
    /// <param name="id">Id del paciente.</param>
    /// <param name="request">Datos completos del paciente.</param>
    /// <response code="200">Paciente actualizado.</response>
    /// <response code="400">Datos inválidos.</response>
    /// <response code="404">No existe un paciente con ese id.</response>
    /// <response code="409">El documento ya pertenece a otro paciente.</response>
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(PacienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PacienteResponse>> Actualizar(int id,
                                                                 [FromBody] PacienteRequest request,
                                                                 CancellationToken ct)
    {
        var actualizado = await _servicio.ActualizarAsync(id, request, ct);
        return actualizado is null ? NoEncontrado(id) : Ok(actualizado);
    }

    /// <summary>Respuesta 404 uniforme en formato ProblemDetails.</summary>
    private ObjectResult NoEncontrado(int id) =>
        Problem(statusCode: StatusCodes.Status404NotFound,
                title: "Paciente no encontrado",
                detail: $"No existe un paciente con id {id}.");
}