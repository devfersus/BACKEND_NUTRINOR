namespace NutriNor.Inventario.Descuento_.Web.Aplicacion.DTOs;

public record ActualizarDescuentoDTO(
    char     TipoValor,
    decimal  Valor,
    DateOnly FechaDesde,
    DateOnly FechaHasta,
    int?     LimiteUso);
