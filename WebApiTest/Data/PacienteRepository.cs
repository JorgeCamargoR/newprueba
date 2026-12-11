using MySqlConnector;
using WebApiTest.Excepciones;
using WebApiTest.Models;

namespace WebApiTest.Data;

/// <summary>
/// Implementación con SQL directo y parámetros (MySqlConnector), sin Entity Framework.
/// </summary>
public class PacienteRepository : IPacienteRepository
{
    private readonly MySqlDataSource _dataSource;
    private readonly ILogger<PacienteRepository> _logger;

    // SELECT común: columnas explícitas (no SELECT *) y JOIN para traer los nombres de los catálogos.
    private const string SelectBase = @"
        SELECT p.id, p.tipo_documento_id, td.nombre AS tipo_documento_nombre,
               p.numero_documento, p.nombre, p.fecha_nacimiento, p.correo,
               p.genero_id, g.nombre AS genero_nombre,
               p.direccion, p.telefono, p.activo
        FROM paciente p
        INNER JOIN tipo_documento td ON td.id = p.tipo_documento_id
        INNER JOIN genero g          ON g.id  = p.genero_id";

    public PacienteRepository(MySqlDataSource dataSource, ILogger<PacienteRepository> logger)
    {
        _dataSource = dataSource;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Paciente>> ObtenerTodosAsync(CancellationToken ct = default)
    {
        const string sql = SelectBase + " ORDER BY p.nombre;";

        try
        {
            await using var conexion = await _dataSource.OpenConnectionAsync(ct);
            await using var comando = new MySqlCommand(sql, conexion);
            await using var lector = await comando.ExecuteReaderAsync(ct);

            var pacientes = new List<Paciente>();
            while (await lector.ReadAsync(ct))
                pacientes.Add(Mapear(lector));

            return pacientes;
        }
        catch (MySqlException ex)
        {
            _logger.LogError(ex, "Error consultando pacientes");
            throw new AccesoDatosException("Error consultando pacientes.", ex);
        }
    }

    public async Task<Paciente?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = SelectBase + " WHERE p.id = @id;";

        try
        {
            await using var conexion = await _dataSource.OpenConnectionAsync(ct);
            await using var comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@id", id);

            await using var lector = await comando.ExecuteReaderAsync(ct);
            return await lector.ReadAsync(ct) ? Mapear(lector) : null;
        }
        catch (MySqlException ex)
        {
            _logger.LogError(ex, "Error consultando el paciente {Id}", id);
            throw new AccesoDatosException("Error consultando el paciente.", ex);
        }
    }

    public async Task<int> CrearAsync(Paciente p, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO paciente
                (tipo_documento_id, numero_documento, nombre, fecha_nacimiento,
                 correo, genero_id, direccion, telefono, activo)
            VALUES
                (@tipoDocumentoId, @numeroDocumento, @nombre, @fechaNacimiento,
                 @correo, @generoId, @direccion, @telefono, @activo);";

        try
        {
            await using var conexion = await _dataSource.OpenConnectionAsync(ct);
            await using var comando = new MySqlCommand(sql, conexion);
            AgregarParametros(comando, p);

            await comando.ExecuteNonQueryAsync(ct);
            return (int)comando.LastInsertedId;
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            // Respaldo: el índice único ux_paciente_documento evita duplicados
            // aunque dos peticiones lleguen al mismo tiempo.
            throw new DocumentoDuplicadoException();
        }
        catch (MySqlException ex)
        {
            _logger.LogError(ex, "Error creando paciente");
            throw new AccesoDatosException("Error creando el paciente.", ex);
        }
    }

    public async Task<bool> ActualizarAsync(Paciente p, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE paciente SET
                tipo_documento_id = @tipoDocumentoId,
                numero_documento  = @numeroDocumento,
                nombre            = @nombre,
                fecha_nacimiento  = @fechaNacimiento,
                correo            = @correo,
                genero_id         = @generoId,
                direccion         = @direccion,
                telefono          = @telefono,
                activo            = @activo
            WHERE id = @id;";

        try
        {
            await using var conexion = await _dataSource.OpenConnectionAsync(ct);
            await using var comando = new MySqlCommand(sql, conexion);
            AgregarParametros(comando, p);
            comando.Parameters.AddWithValue("@id", p.Id);

            // MySqlConnector cuenta las filas encontradas (no solo las modificadas),
            // así que 0 significa que el id no existe.
            return await comando.ExecuteNonQueryAsync(ct) > 0;
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            throw new DocumentoDuplicadoException();
        }
        catch (MySqlException ex)
        {
            _logger.LogError(ex, "Error actualizando el paciente {Id}", p.Id);
            throw new AccesoDatosException("Error actualizando el paciente.", ex);
        }
    }

    public async Task<bool> ExisteDocumentoAsync(byte tipoDocumentoId, string numeroDocumento,
                                                 int? excluirId = null, CancellationToken ct = default)
    {
        // Usa el índice único (tipo_documento_id, numero_documento).
        const string sql = @"
            SELECT EXISTS(
                SELECT 1 FROM paciente
                WHERE tipo_documento_id = @tipo
                  AND numero_documento  = @numero
                  AND id <> @excluirId);";

        try
        {
            await using var conexion = await _dataSource.OpenConnectionAsync(ct);
            await using var comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@tipo", tipoDocumentoId);
            comando.Parameters.AddWithValue("@numero", numeroDocumento);
            comando.Parameters.AddWithValue("@excluirId", excluirId ?? 0);

            return Convert.ToInt32(await comando.ExecuteScalarAsync(ct)) == 1;
        }
        catch (MySqlException ex)
        {
            _logger.LogError(ex, "Error verificando documento duplicado");
            throw new AccesoDatosException("Error verificando el documento.", ex);
        }
    }

    // ---------- Auxiliares ----------

    /// <summary>Parámetros compartidos por INSERT y UPDATE.</summary>
    private static void AgregarParametros(MySqlCommand comando, Paciente p)
    {
        comando.Parameters.AddWithValue("@tipoDocumentoId", p.TipoDocumentoId);
        comando.Parameters.AddWithValue("@numeroDocumento", p.NumeroDocumento);
        comando.Parameters.AddWithValue("@nombre", p.Nombre);
        comando.Parameters.AddWithValue("@fechaNacimiento", p.FechaNacimiento);
        comando.Parameters.AddWithValue("@correo", p.Correo);
        comando.Parameters.AddWithValue("@generoId", p.GeneroId);
        comando.Parameters.AddWithValue("@direccion", (object?)p.Direccion ?? DBNull.Value);
        comando.Parameters.AddWithValue("@telefono", (object?)p.Telefono ?? DBNull.Value);
        comando.Parameters.AddWithValue("@activo", p.Activo);
    }

    /// <summary>Convierte la fila actual del lector en un Paciente.</summary>
    private static Paciente Mapear(MySqlDataReader r) => new()
    {
        Id                  = r.GetInt32("id"),
        TipoDocumentoId     = r.GetByte("tipo_documento_id"),
        TipoDocumentoNombre = r.GetString("tipo_documento_nombre"),
        NumeroDocumento     = r.GetString("numero_documento"),
        Nombre              = r.GetString("nombre"),
        FechaNacimiento     = r.GetDateOnly("fecha_nacimiento"),
        Correo              = r.GetString("correo"),
        GeneroId            = r.GetByte("genero_id"),
        GeneroNombre        = r.GetString("genero_nombre"),
        Direccion           = r.IsDBNull(r.GetOrdinal("direccion")) ? null : r.GetString("direccion"),
        Telefono            = r.IsDBNull(r.GetOrdinal("telefono"))  ? null : r.GetString("telefono"),
        Activo              = r.GetBoolean("activo")
    };
}