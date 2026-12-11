using WebApiTest.Dtos;

namespace WebApiTest.Services;

/// <summary>
/// Lógica de negocio de pacientes.
/// </summary>
public interface IPacienteService
{
    Task<IReadOnlyList<PacienteResponse>> ObtenerTodosAsync(CancellationToken ct = default);

    /// <summary>Devuelve null si el paciente no existe.</summary>
    Task<PacienteResponse?> ObtenerPorIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Crea un paciente y lo devuelve con su id.
    /// Lanza DocumentoDuplicadoException o ValidacionNegocioException.
    /// </summary>
    Task<PacienteResponse> CrearAsync(PacienteRequest request, CancellationToken ct = default);

    /// <summary>
    /// Actualiza un paciente. Devuelve null si no existe.
    /// Lanza DocumentoDuplicadoException o ValidacionNegocioException.
    /// </summary>
    Task<PacienteResponse?> ActualizarAsync(int id, PacienteRequest request, CancellationToken ct = default);
}