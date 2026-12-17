namespace NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;

public record ProductoPrecioAlmacenDTO(
    int     Id,
    int     IdProducto,
    int     IdAlmacen,
    decimal PrecioVenta);

public record RegistrarPrecioAlmacenDTO(
    int     IdProducto,
    int     IdAlmacen,
    decimal PrecioVenta);

public record ActualizarPrecioAlmacenDTO(
    decimal PrecioVenta);
