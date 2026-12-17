namespace NutriNor.Inventario.Descuento_.Web.Aplicacion.DTOs;

public record DescuentoDetalleDTO(
    int              Id,
    char             TipoValor,
    decimal          Valor,
    DateOnly         FechaDesde,
    DateOnly         FechaHasta,
    int?             LimiteUso,
    int              VecesUsado,
    char             AplicarA,
    bool             Activo,
    DateTime         FechaCreacion,
    List<int>        IdProductos,
    List<int>        IdCategorias);
