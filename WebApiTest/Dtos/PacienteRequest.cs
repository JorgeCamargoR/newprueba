using System.ComponentModel.DataAnnotations;
using WebApiTest.Validaciones;

namespace WebApiTest.Dtos;

/// <summary>
/// Datos que envía el cliente para crear o actualizar un paciente.
/// </summary>
public class PacienteRequest
{
    /// <summary>Id del tipo de documento (catálogo tipo_documento).</summary>
    [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
    [Range(1, 255, ErrorMessage = "Tipo de documento inválido.")]
    public byte? TipoDocumentoId { get; set; }

    /// <summary>Número de documento: de 5 a 20 caracteres alfanuméricos.</summary>
    [Required(ErrorMessage = "El número de documento es obligatorio.")]
    [RegularExpression(@"^[A-Za-z0-9]{5,20}$",
        ErrorMessage = "El número de documento debe tener entre 5 y 20 caracteres alfanuméricos.")]
    public string NumeroDocumento { get; set; } = "";

    /// <summary>Nombre completo: solo letras, espacios, apóstrofo, punto y guion.</summary>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
    [RegularExpression(@"^[\p{L} '.-]+$", ErrorMessage = "El nombre solo puede contener letras y espacios.")]
    public string Nombre { get; set; } = "";

    /// <summary>Fecha de nacimiento en formato yyyy-MM-dd.</summary>
    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [FechaNacimientoValida]
    public DateOnly? FechaNacimiento { get; set; }

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [StringLength(150)]
    public string Correo { get; set; } = "";

    /// <summary>Id del género (catálogo genero).</summary>
    [Required(ErrorMessage = "El género es obligatorio.")]
    [Range(1, 255, ErrorMessage = "Género inválido.")]
    public byte? GeneroId { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }

    [RegularExpression(@"^\+?[0-9]{7,15}$",
        ErrorMessage = "El teléfono debe tener entre 7 y 15 dígitos.")]
    public string? Telefono { get; set; }

    public bool Activo { get; set; } = true;
}