namespace WebApiTest.Dtos;

/// <summary>Catálogos que necesita el formulario en una sola llamada.</summary>
public record CatalogosResponse(
    IReadOnlyList<CatalogoItem> TiposDocumento,
    IReadOnlyList<CatalogoItem> Generos);