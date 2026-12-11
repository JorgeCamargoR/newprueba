using WebApiTest.Models;

namespace WebApiTest.Data;

/// <summary>
/// Acceso a datos de la tabla paciente.
/// </summary>
public interface IPacienteRepository
{
    Task<IReadOnlyList<Paciente>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<Paciente?> ObtenerPorIdAsync(int id, CancellationToken ct = default);

    /// <summary>Inserta el paciente y devuelve el id generado.</summary>
    Task<int> CrearAsync(Paciente paciente, CancellationToken ct = default);

    /// <summary>Actualiza el paciente. Devuelve false si no existe.</summary>
    Task<bool> ActualizarAsync(Paciente paciente, CancellationToken ct = default);

    /// <summary>
    /// Indica si ya existe otro paciente con el mismo documento.
    /// <paramref name="excluirId"/> sirve para ignorar al propio paciente al actualizar.
    /// </summary>
    Task<bool> ExisteDocumentoAsync(byte tipoDocumentoId, string numeroDocumento,
                                    int? excluirId = null, CancellationToken ct = default);
}