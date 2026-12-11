using WebApiTest.Data;
using WebApiTest.Dtos;
using WebApiTest.Excepciones;
using WebApiTest.Models;

namespace WebApiTest.Services;

/// <summary>
/// Aplica las reglas de negocio de pacientes y delega el SQL a los repositorios.
/// </summary>
public class PacienteService : IPacienteService
{
    private readonly IPacienteRepository _pacientes;
    private readonly ICatalogoRepository _catalogos;

    public PacienteService(IPacienteRepository pacientes, ICatalogoRepository catalogos)
    {
        _pacientes = pacientes;
        _catalogos = catalogos;
    }

    public async Task<IReadOnlyList<PacienteResponse>> ObtenerTodosAsync(CancellationToken ct = default)
    {
        var pacientes = await _pacientes.ObtenerTodosAsync(ct);
        return pacientes.Select(PacienteResponse.Desde).ToList();
    }

    public async Task<PacienteResponse?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var paciente = await _pacientes.ObtenerPorIdAsync(id, ct);
        return paciente is null ? null : PacienteResponse.Desde(paciente);
    }

    public async Task<PacienteResponse> CrearAsync(PacienteRequest request, CancellationToken ct = default)
    {
        var paciente = ANormalizado(request);

        await ValidarReglasAsync(paciente, excluirId: null, ct);

        paciente.Id = await _pacientes.CrearAsync(paciente, ct);

        // Se vuelve a leer para devolver también los nombres de los catálogos.
        var creado = await _pacientes.ObtenerPorIdAsync(paciente.Id, ct);
        return PacienteResponse.Desde(creado!);
    }

    public async Task<PacienteResponse?> ActualizarAsync(int id, PacienteRequest request, CancellationToken ct = default)
    {
        // 1. Si no existe, no hay nada que validar: el controlador responde 404.
        if (await _pacientes.ObtenerPorIdAsync(id, ct) is null)
            return null;

        var paciente = ANormalizado(request);
        paciente.Id = id;

        // 2. Reglas de negocio, ignorando al propio paciente en la búsqueda de duplicados.
        await ValidarReglasAsync(paciente, excluirId: id, ct);

        // 3. Guardar. Si alguien lo borró entre medio, también es "no encontrado".
        if (!await _pacientes.ActualizarAsync(paciente, ct))
            return null;

        var actualizado = await _pacientes.ObtenerPorIdAsync(id, ct);
        return actualizado is null ? null : PacienteResponse.Desde(actualizado);
    }

    // ---------- Reglas de negocio ----------

    /// <summary>
    /// Verifica que los catálogos existan y que el documento no esté repetido.
    /// </summary>
    private async Task ValidarReglasAsync(Paciente p, int? excluirId, CancellationToken ct)
    {
        if (!await _catalogos.ExisteTipoDocumentoAsync(p.TipoDocumentoId, ct))
            throw new ValidacionNegocioException(nameof(PacienteRequest.TipoDocumentoId),
                "El tipo de documento no existe.");

        if (!await _catalogos.ExisteGeneroAsync(p.GeneroId, ct))
            throw new ValidacionNegocioException(nameof(PacienteRequest.GeneroId),
                "El género no existe.");

        if (await _pacientes.ExisteDocumentoAsync(p.TipoDocumentoId, p.NumeroDocumento, excluirId, ct))
            throw new DocumentoDuplicadoException();
    }

    /// <summary>
    /// Convierte el request en modelo y limpia los datos: quita espacios,
    /// pone el documento en mayúsculas, el correo en minúsculas y los opcionales vacíos en null.
    /// Los valores nulos ya fueron rechazados por las validaciones del DTO.
    /// </summary>
    private static Paciente ANormalizado(PacienteRequest r) => new()
    {
        TipoDocumentoId = r.TipoDocumentoId!.Value,
        NumeroDocumento = r.NumeroDocumento.Trim().ToUpperInvariant(),
        Nombre          = string.Join(' ', r.Nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries)),
        FechaNacimiento = r.FechaNacimiento!.Value,
        Correo          = r.Correo.Trim().ToLowerInvariant(),
        GeneroId        = r.GeneroId!.Value,
        Direccion       = string.IsNullOrWhiteSpace(r.Direccion) ? null : r.Direccion.Trim(),
        Telefono        = string.IsNullOrWhiteSpace(r.Telefono)  ? null : r.Telefono.Trim(),
        Activo          = r.Activo
    };
}