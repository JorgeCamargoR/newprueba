using WebApiTest.Dtos;

namespace WebApiTest.Services;

public interface ICatalogoService
{
    /// <summary>Devuelve los tipos de documento y los géneros.</summary>
    Task<CatalogosResponse> ObtenerTodosAsync(CancellationToken ct = default);
}