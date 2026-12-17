namespace NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;

public record ProductoPrecioUnidadDTO(
    int     Id,
    int     IdProducto,
    int     IdUnidadMedida,
    decimal Factor,
    decimal PrecioVenta);

public record RegistrarPrecioUnidadDTO(
    int     IdProducto,
    int     IdUnidadMedida,
    decimal Factor,
    decimal PrecioVenta);

public record ActualizarPrecioUnidadDTO(
    decimal Factor,
    decimal PrecioVenta);
