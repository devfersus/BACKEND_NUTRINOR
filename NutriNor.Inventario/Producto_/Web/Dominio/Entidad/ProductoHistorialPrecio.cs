namespace NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

/// <summary>
/// Registro histórico de cambios de precio (tabla producto_historial_precio).
/// id_usuario es FK cross-módulo → solo entero.
/// </summary>
public class ProductoHistorialPrecio
{
    public int      Id                   { get; private set; }
    public int      IdProducto           { get; private set; }
    public decimal? PrecioVentaAnterior  { get; private set; }
    public decimal  PrecioVentaNuevo     { get; private set; }
    public DateTime Fecha                { get; private set; }
    public int?     IdUsuario            { get; private set; }

    private ProductoHistorialPrecio() { }

    public static ProductoHistorialPrecio Registrar(
        int      idProducto,
        decimal? precioAnterior,
        decimal  precioNuevo,
        int?     idUsuario)
    {
        if (precioNuevo < 0)
            throw new ArgumentException("El nuevo precio de venta no puede ser negativo.");

        return new ProductoHistorialPrecio
        {
            IdProducto          = idProducto,
            PrecioVentaAnterior = precioAnterior,
            PrecioVentaNuevo    = precioNuevo,
            Fecha               = DateTime.Now,
            IdUsuario           = idUsuario
        };
    }
}
