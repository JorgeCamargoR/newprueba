namespace WebApiTest.Excepciones;

/// <summary>
/// Error inesperado al acceder a la base de datos. Envuelve la excepción original
/// para registrarla en el log sin exponer su detalle al cliente.
/// </summary>
public class AccesoDatosException : Exception
{
    public AccesoDatosException(string mensaje, Exception interna)
        : base(mensaje, interna) { }
}