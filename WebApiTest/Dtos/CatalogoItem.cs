namespace WebApiTest.Dtos;

/// <summary>Un elemento de catálogo (tipo de documento o género) para llenar los combos del frontend.</summary>
public record CatalogoItem(byte Id, string Codigo, string Nombre);