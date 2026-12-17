namespace NutriNor.Compras.Compra_.Web.Dominio.Entidad;

/// <summary>
/// Precio de venta por unidad de medida de un detalle de compra.
/// Mapea la tabla "detalle_compra_precio_unidad".
/// </summary>
public class DetalleCompraPrecioUnidad
{
    public int     Id              { get; private set; }
    public int     IdDetalleCompra { get; private set; }
    public int     IdUnidadMedida  { get; private set; }
    public decimal PrecioVenta     { get; private set; }

    // Navegación
    public DetalleCompra? DetalleCompraNav { get; private set; }

    private DetalleCompraPrecioUnidad() { }

    public static DetalleCompraPrecioUnidad Crear(int idDetalleCompra, int idUnidadMedida, decimal precioVenta)
    {
        if (precioVenta < 0)
            throw new ArgumentException("El precio de venta no puede ser negativo.", nameof(precioVenta));
        return new DetalleCompraPrecioUnidad
        {
            IdDetalleCompra = idDetalleCompra,
            IdUnidadMedida  = idUnidadMedida,
            PrecioVenta     = precioVenta
        };
    }

    public void ActualizarPrecio(decimal precioVenta)
    {
        if (precioVenta < 0)
            throw new ArgumentException("El precio de venta no puede ser negativo.", nameof(precioVenta));
        PrecioVenta = precioVenta;
    }
}
