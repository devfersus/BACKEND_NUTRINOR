using NutriNor.Ventas.Proforma_.Web.Dominio.Excepciones;

namespace NutriNor.Ventas.Proforma_.Web.Dominio.Entidad;

/// <summary>
/// Línea de detalle de una proforma. Mapea "detalle_proforma".
/// La columna "importe" es GENERATED ALWAYS AS → solo lectura desde BD.
/// </summary>
public class DetalleProforma
{
    public int     Id               { get; private set; }
    public int     IdProforma       { get; private set; }
    public short   NumeroItem       { get; private set; }
    public int     IdProducto       { get; private set; }   // FK cross-módulo
    public int     IdAlmacen        { get; private set; }   // FK cross-módulo
    public int     IdUnidadMedida   { get; private set; }   // FK cross-módulo
    public short   IdAfectacionIgv  { get; private set; }
    public decimal Cantidad         { get; private set; }
    public decimal PrecioUnitario   { get; private set; }
    public decimal Descuento        { get; private set; }
    /// <summary>Columna GENERATED ALWAYS AS en BD. Solo lectura.</summary>
    public decimal Importe          { get; private set; }

    // Navegación
    public Proforma? ProformaNav { get; private set; }

    private DetalleProforma() { }

    public static DetalleProforma Crear(
        int     idProforma,
        short   numeroItem,
        int     idProducto,
        int     idAlmacen,
        int     idUnidadMedida,
        short   idAfectacionIgv,
        decimal cantidad,
        decimal precioUnitario,
        decimal descuento)
    {
        if (cantidad <= 0)
            throw new ProformaExcepcionDominio("La cantidad del detalle debe ser mayor a cero.");
        if (precioUnitario < 0)
            throw new ProformaExcepcionDominio("El precio unitario no puede ser negativo.");

        return new DetalleProforma
        {
            IdProforma      = idProforma,
            NumeroItem      = numeroItem,
            IdProducto      = idProducto,
            IdAlmacen       = idAlmacen,
            IdUnidadMedida  = idUnidadMedida,
            IdAfectacionIgv = idAfectacionIgv,
            Cantidad        = cantidad,
            PrecioUnitario  = precioUnitario,
            Descuento       = descuento
        };
    }

    public void ActualizarPrecio(decimal precioUnitario, decimal descuento)
    {
        if (precioUnitario < 0)
            throw new ProformaExcepcionDominio("El precio unitario no puede ser negativo.");
        PrecioUnitario = precioUnitario;
        Descuento      = descuento;
    }
}
