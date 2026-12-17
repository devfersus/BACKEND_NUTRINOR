using NutriNor.Inventario.Producto_.Web.Dominio.Excepciones;

namespace NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

/// <summary>
/// Precio de venta por unidad de medida alternativa (tabla producto_precio_unidad).
/// </summary>
public class ProductoPrecioUnidad
{
    public int     Id              { get; private set; }
    public int     IdProducto      { get; private set; }
    public int     IdUnidadMedida  { get; private set; }
    public decimal Factor          { get; private set; } = 1;
    public decimal PrecioVenta     { get; private set; }

    private ProductoPrecioUnidad() { }

    public static ProductoPrecioUnidad Registrar(int idProducto, int idUnidadMedida, decimal factor, decimal precioVenta)
    {
        if (factor <= 0)
            throw new ProductoExcepcionDominio("El factor de conversión debe ser mayor que cero.");
        if (precioVenta < 0)
            throw new ProductoExcepcionDominio("El precio de venta no puede ser negativo.");

        return new ProductoPrecioUnidad
        {
            IdProducto     = idProducto,
            IdUnidadMedida = idUnidadMedida,
            Factor         = factor,
            PrecioVenta    = precioVenta
        };
    }

    public void Actualizar(decimal factor, decimal precioVenta)
    {
        if (factor <= 0)
            throw new ProductoExcepcionDominio("El factor de conversión debe ser mayor que cero.");
        if (precioVenta < 0)
            throw new ProductoExcepcionDominio("El precio de venta no puede ser negativo.");

        Factor      = factor;
        PrecioVenta = precioVenta;
    }
}
