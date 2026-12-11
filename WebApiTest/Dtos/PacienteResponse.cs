using WebApiTest.Models;

namespace WebApiTest.Dtos;

/// <summary>
/// Paciente tal como lo devuelve la API.
/// </summary>
public class PacienteResponse
{
    public int Id { get; set; }
    public byte TipoDocumentoId { get; set; }
    public string TipoDocumento { get; set; } = "";
    public string NumeroDocumento { get; set; } = "";
    public string Nombre { get; set; } = "";
    public DateOnly FechaNacimiento { get; set; }
    public string Correo { get; set; } = "";
    public byte GeneroId { get; set; }
    public string Genero { get; set; } = "";
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public bool Activo { get; set; }

    /// <summary>Convierte el modelo de datos en la respuesta de la API.</summary>
    public static PacienteResponse Desde(Paciente p) => new()
    {
        Id = p.Id,
        TipoDocumentoId = p.TipoDocumentoId,
        TipoDocumento = p.TipoDocumentoNombre,
        NumeroDocumento = p.NumeroDocumento,
        Nombre = p.Nombre,
        FechaNacimiento = p.FechaNacimiento,
        Correo = p.Correo,
        GeneroId = p.GeneroId,
        Genero = p.GeneroNombre,
        Direccion = p.Direccion,
        Telefono = p.Telefono,
        Activo = p.Activo
    };
}