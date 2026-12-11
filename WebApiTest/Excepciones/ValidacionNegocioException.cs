namespace WebApiTest.Excepciones;

/// <summary>
/// Dato que pasa las validaciones de formato pero no cumple una regla de negocio
/// (por ejemplo, un id de catálogo que no existe). Se responde como 400.
/// </summary>
public class ValidacionNegocioException : Exception
{
    /// <summary>Campo que causó el error (para mostrarlo en el formulario).</summary>
    public string Campo { get; }

    public ValidacionNegocioException(string campo, string mensaje) : base(mensaje)
    {
        Campo = campo;
    }
}