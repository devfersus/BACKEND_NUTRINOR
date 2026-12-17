namespace NutriNor.Inventario.Descuento_.Web.Aplicacion.DTOs;

public record DescuentoListadoDTO(
    int      Id,
    char     TipoValor,
    decimal  Valor,
    DateOnly FechaDesde,
    DateOnly FechaHasta,
    int?     LimiteUso,
    int      VecesUsado,
    char     AplicarA,
    bool     Activo,
    DateTime FechaCreacion);
