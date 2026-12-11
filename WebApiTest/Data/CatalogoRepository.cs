using MySqlConnector;
using WebApiTest.Dtos;
using WebApiTest.Excepciones;

namespace WebApiTest.Data;

/// <summary>
/// Consultas a los catálogos. Los nombres de tabla son constantes del código,
/// nunca vienen del usuario. Los valores siempre van como parámetros.
/// </summary>
public class CatalogoRepository : ICatalogoRepository
{
    private readonly MySqlDataSource _dataSource;
    private readonly ILogger<CatalogoRepository> _logger;

    public CatalogoRepository(MySqlDataSource dataSource, ILogger<CatalogoRepository> logger)
    {
        _dataSource = dataSource;
        _logger = logger;
    }

    public Task<IReadOnlyList<CatalogoItem>> ObtenerTiposDocumentoAsync(CancellationToken ct = default) =>
        ListarAsync("SELECT id, codigo, nombre FROM tipo_documento ORDER BY nombre;", ct);

    public Task<IReadOnlyList<CatalogoItem>> ObtenerGenerosAsync(CancellationToken ct = default) =>
        ListarAsync("SELECT id, codigo, nombre FROM genero ORDER BY nombre;", ct);

    public Task<bool> ExisteTipoDocumentoAsync(byte id, CancellationToken ct = default) =>
        ExisteAsync("SELECT EXISTS(SELECT 1 FROM tipo_documento WHERE id = @id);", id, ct);

    public Task<bool> ExisteGeneroAsync(byte id, CancellationToken ct = default) =>
        ExisteAsync("SELECT EXISTS(SELECT 1 FROM genero WHERE id = @id);", id, ct);

    private async Task<IReadOnlyList<CatalogoItem>> ListarAsync(string sql, CancellationToken ct)
    {
        try
        {
            await using var conexion = await _dataSource.OpenConnectionAsync(ct);
            await using var comando = new MySqlCommand(sql, conexion);
            await using var lector = await comando.ExecuteReaderAsync(ct);

            var items = new List<CatalogoItem>();
            while (await lector.ReadAsync(ct))
                items.Add(new CatalogoItem(lector.GetByte("id"),
                                           lector.GetString("codigo"),
                                           lector.GetString("nombre")));
            return items;
        }
        catch (MySqlException ex)
        {
            _logger.LogError(ex, "Error consultando catálogo");
            throw new AccesoDatosException("Error consultando catálogo.", ex);
        }
    }

    private async Task<bool> ExisteAsync(string sql, byte id, CancellationToken ct)
    {
        try
        {
            await using var conexion = await _dataSource.OpenConnectionAsync(ct);
            await using var comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(await comando.ExecuteScalarAsync(ct)) == 1;
        }
        catch (MySqlException ex)
        {
            _logger.LogError(ex, "Error verificando catálogo");
            throw new AccesoDatosException("Error verificando catálogo.", ex);
        }
    }
}