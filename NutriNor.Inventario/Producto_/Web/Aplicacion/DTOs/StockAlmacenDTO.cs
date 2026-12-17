namespace NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;

public record StockAlmacenDTO(
    int     Id,
    int     IdProducto,
    int     IdAlmacen,
    decimal Stock);
