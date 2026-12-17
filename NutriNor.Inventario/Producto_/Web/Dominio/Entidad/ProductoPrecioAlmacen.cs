using NutriNor.Inventario.Producto_.Web.Dominio.Excepciones;

namespace NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

/// <summary>
/// Precio de venta específico por almacén (tabla producto_precio_almacen).
/// </summary>
public class ProductoPrecioAlmacen
{
    public int     Id          { get; private set; }
    public int     IdProducto  { get; private set; }
    public int     IdAlmacen   { get; private set; }
    public decimal PrecioVenta { get; private set; }

    private ProductoPrecioAlmacen() { }

    public static ProductoPrecioAlmacen Registrar(int idProducto, int idAlmacen, decimal precioVenta)
    {
        if (precioVenta < 0)
            throw new ProductoExcepcionDominio("El precio de venta no puede ser negativo.");

        return new ProductoPrecioAlmacen
        {
            IdProducto  = idProducto,
            IdAlmacen   = idAlmacen,
            PrecioVenta = precioVenta
        };
    }

    public void ActualizarPrecio(decimal precioVenta)
    {
        if (precioVenta < 0)
            throw new ProductoExcepcionDominio("El precio de venta no puede ser negativo.");
        PrecioVenta = precioVenta;
    }
}
