namespace NutriNor.Inventario.Descuento_.Web.Aplicacion.DTOs;

public record RegistrarDescuentoDTO(
    char     TipoValor,
    decimal  Valor,
    DateOnly FechaDesde,
    DateOnly FechaHasta,
    int?     LimiteUso,
    char     AplicarA,
    List<int> IdProductos,
    List<int> IdCategorias);
