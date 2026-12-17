namespace NutriNor.Inventario.Catalogos_.Web.Aplicacion.DTOs;

public record VarianteValorDTO(
    int    Id,
    int    IdVariante,
    string Valor);

public record RegistrarVarianteValorDTO(
    int    IdVariante,
    string Valor);

public record ActualizarVarianteValorDTO(
    string Valor);
