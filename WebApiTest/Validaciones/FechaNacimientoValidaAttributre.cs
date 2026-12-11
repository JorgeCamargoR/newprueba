using System.ComponentModel.DataAnnotations;

namespace WebApiTest.Validaciones;

/// <summary>
/// Valida que la fecha de nacimiento no sea futura ni de hace más de 120 años.
/// Si el valor es nulo no valida nada, porque eso lo cubre [Required].
/// </summary>
public class FechaNacimientoValidaAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is null) return ValidationResult.Success;

        var miembro = new[] { context.MemberName ?? "FechaNacimiento" };

        if (value is not DateOnly fecha)
            return new ValidationResult("Formato de fecha inválido (use yyyy-MM-dd).", miembro);

        var hoy = DateOnly.FromDateTime(DateTime.Today);

        if (fecha > hoy)
            return new ValidationResult("La fecha de nacimiento no puede ser futura.", miembro);

        if (fecha < hoy.AddYears(-120))
            return new ValidationResult("La fecha de nacimiento no es válida.", miembro);

        return ValidationResult.Success;
    }
}