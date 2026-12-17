namespace NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;

public record ProductoHistorialPrecioDTO(
    int      Id,
    int      IdProducto,
    decimal? PrecioVentaAnterior,
    decimal  PrecioVentaNuevo,
    DateTime Fecha,
    int?     IdUsuario);
