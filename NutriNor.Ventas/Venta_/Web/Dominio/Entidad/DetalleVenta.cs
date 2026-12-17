using NutriNor.Ventas.Venta_.Web.Dominio.Excepciones;

namespace NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

/// <summary>
/// Línea de detalle de una venta. Mapea la tabla "detalle_venta".
/// La columna "importe" es GENERATED ALWAYS AS → solo lectura desde BD.
/// </summary>
public class DetalleVenta
{
    public int      Id               { get; private set; }
    public int      IdVenta          { get; private set; }
    public short    NumeroItem       { get; private set; }
    public int      IdProducto       { get; private set; }   // FK cross-módulo
    public int      IdAlmacen        { get; private set; }   // FK cross-módulo
    public int      IdUnidadMedida   { get; private set; }   // FK cross-módulo
    public short    IdAfectacionIgv  { get; private set; }
    public decimal  Cantidad         { get; private set; }
    public decimal  CantidadBase     { get; private set; }
    public decimal  PrecioUnitario   { get; private set; }
    public char     TipoDescuento    { get; private set; } = 'N';
    public decimal  ValorDescuento   { get; private set; }
    public decimal  Descuento        { get; private set; }
    /// <summary>Columna GENERATED ALWAYS AS en BD. Solo lectura.</summary>
    public decimal  Importe          { get; private set; }
    public decimal? CostoUnitario    { get; private set; }
    public int?     IdProductoLote   { get; private set; }   // FK cross-módulo

    // Navegación
    public Venta? VentaNav { get; private set; }

    private DetalleVenta() { }

    public static DetalleVenta Crear(
        int     idVenta,
        short   numeroItem,
        int     idProducto,
        int     idAlmacen,
        int     idUnidadMedida,
        short   idAfectacionIgv,
        decimal cantidad,
        decimal cantidadBase,
        decimal precioUnitario,
        char    tipoDescuento,
        decimal valorDescuento,
        decimal descuento,
        decimal? costoUnitario,
        int?    idProductoLote)
    {
        if (cantidad <= 0)
            throw new VentaExcepcionDominio("La cantidad del detalle debe ser mayor a cero.");
        if (precioUnitario < 0)
            throw new VentaExcepcionDominio("El precio unitario no puede ser negativo.");
        if (tipoDescuento != 'N' && tipoDescuento != 'P' && tipoDescuento != 'M')
            throw new VentaExcepcionDominio("El tipo de descuento debe ser 'N', 'P' o 'M'.");

        return new DetalleVenta
        {
            IdVenta         = idVenta,
            NumeroItem      = numeroItem,
            IdProducto      = idProducto,
            IdAlmacen       = idAlmacen,
            IdUnidadMedida  = idUnidadMedida,
            IdAfectacionIgv = idAfectacionIgv,
            Cantidad        = cantidad,
            CantidadBase    = cantidadBase,
            PrecioUnitario  = precioUnitario,
            TipoDescuento   = tipoDescuento,
            ValorDescuento  = valorDescuento,
            Descuento       = descuento,
            CostoUnitario   = costoUnitario,
            IdProductoLote  = idProductoLote
        };
    }

    public void ActualizarCosto(decimal costoUnitario) => CostoUnitario = costoUnitario;
}
