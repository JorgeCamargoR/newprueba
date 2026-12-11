using WebApiTest.Data;
using WebApiTest.Dtos;

namespace WebApiTest.Services;

public class CatalogoService : ICatalogoService
{
    private readonly ICatalogoRepository _catalogos;

    public CatalogoService(ICatalogoRepository catalogos) => _catalogos = catalogos;

    public async Task<CatalogosResponse> ObtenerTodosAsync(CancellationToken ct = default)
    {
        var tipos   = await _catalogos.ObtenerTiposDocumentoAsync(ct);
        var generos = await _catalogos.ObtenerGenerosAsync(ct);
        return new CatalogosResponse(tipos, generos);
    }
}