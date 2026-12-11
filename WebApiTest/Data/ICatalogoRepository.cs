using WebApiTest.Dtos;

namespace WebApiTest.Data;

/// <summary>
/// Acceso a las tablas de catálogo (tipo_documento, genero).
/// </summary>
public interface ICatalogoRepository
{
    Task<IReadOnlyList<CatalogoItem>> ObtenerTiposDocumentoAsync(CancellationToken ct = default);
    Task<IReadOnlyList<CatalogoItem>> ObtenerGenerosAsync(CancellationToken ct = default);
    Task<bool> ExisteTipoDocumentoAsync(byte id, CancellationToken ct = default);
    Task<bool> ExisteGeneroAsync(byte id, CancellationToken ct = default);
}