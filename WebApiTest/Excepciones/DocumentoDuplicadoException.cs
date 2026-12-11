namespace WebApiTest.Excepciones;

/// <summary>
/// Se lanza cuando ya existe un paciente con el mismo tipo y número de documento.
/// </summary>
public class DocumentoDuplicadoException : Exception
{
    public DocumentoDuplicadoException()
        : base("Ya existe un paciente con ese tipo y número de documento.") { }
}