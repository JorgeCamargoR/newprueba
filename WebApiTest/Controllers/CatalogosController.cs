using Microsoft.AspNetCore.Mvc;
using WebApiTest.Dtos;
using WebApiTest.Services;

namespace WebApiTest.Controllers;

/// <summary>
/// Catálogos para los combos del formulario.
/// </summary>
[ApiController]
[Route("api/catalogos")]
[Produces("application/json")]
public class CatalogosController : ControllerBase
{
    private readonly ICatalogoService _servicio;

    public CatalogosController(ICatalogoService servicio) => _servicio = servicio;

    /// <summary>Obtiene los tipos de documento y los géneros.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(CatalogosResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CatalogosResponse>> Obtener(CancellationToken ct)
    {
        return Ok(await _servicio.ObtenerTodosAsync(ct));
    }
}