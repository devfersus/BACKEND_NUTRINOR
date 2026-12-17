using NutriNor.Ventas.Venta_.Web.Dominio.Excepciones;

namespace NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

/// <summary>
/// Línea de detalle de una orden de despacho. Mapea "detalle_orden_despacho".
/// </summary>
public class DetalleOrdenDespacho
{
    public int     Id               { get; private set; }
    public int     IdOrdenDespacho  { get; private set; }
    public int     IdProducto       { get; private set; }   // FK cross-módulo
    public int     IdUnidadMedida   { get; private set; }   // FK cross-módulo
    public decimal Cantidad         { get; private set; }
    public short   NumeroItem       { get; private set; }

    // Navegación
    public OrdenDespacho? OrdenDespachoNav { get; private set; }

    private DetalleOrdenDespacho() { }

    public static DetalleOrdenDespacho Crear(
        int     idOrdenDespacho,
        int     idProducto,
        int     idUnidadMedida,
        decimal cantidad,
        short   numeroItem)
    {
        if (cantidad <= 0)
            throw new VentaExcepcionDominio("La cantidad del detalle de despacho debe ser mayor a cero.");
        return new DetalleOrdenDespacho
        {
            IdOrdenDespacho = idOrdenDespacho,
            IdProducto      = idProducto,
            IdUnidadMedida  = idUnidadMedida,
            Cantidad        = cantidad,
            NumeroItem      = numeroItem
        };
    }
}
