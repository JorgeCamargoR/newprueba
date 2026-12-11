namespace WebApiTest.Models;

/// <summary>
/// Representa una fila de la tabla <c>paciente</c>, junto con los nombres
/// de los catálogos que trae el JOIN.
/// </summary>
public class Paciente
{
    public int Id { get; set; }
    public byte TipoDocumentoId { get; set; }
    public string TipoDocumentoNombre { get; set; } = "";
    public string NumeroDocumento { get; set; } = "";
    public string Nombre { get; set; } = "";
    public DateOnly FechaNacimiento { get; set; }
    public string Correo { get; set; } = "";
    public byte GeneroId { get; set; }
    public string GeneroNombre { get; set; } = "";
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public bool Activo { get; set; }
}