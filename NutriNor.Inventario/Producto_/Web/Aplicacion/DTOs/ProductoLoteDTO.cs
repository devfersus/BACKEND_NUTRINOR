namespace NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;

public record ProductoLoteDTO(
    int       Id,
    int       IdProducto,
    int       IdAlmacen,
    string    CodigoLote,
    DateOnly? FechaVencimiento,
    decimal   Cantidad,
    bool      Activo);

public record RegistrarProductoLoteDTO(
    int       IdProducto,
    int       IdAlmacen,
    string    CodigoLote,
    DateOnly? FechaVencimiento,
    decimal   Cantidad);

public record ActualizarProductoLoteDTO(
    decimal   Cantidad,
    bool      Activo);
