namespace NutriNor.Compras.Catalogos_.Web.Aplicacion.DTOs;

public record ProductoAbastecimientoDTO(
    int     Id,
    int     IdProducto,
    decimal PeriodosOptimos);

public record RegistrarProductoAbastecimientoDTO(
    int     IdProducto,
    decimal PeriodosOptimos);

public record ActualizarProductoAbastecimientoDTO(
    decimal PeriodosOptimos);
