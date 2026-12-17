namespace NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

/// <summary>
/// Orden de despacho de una venta. Mapea la tabla "orden_despacho".
/// </summary>
public class OrdenDespacho
{
    public int      Id              { get; private set; }
    public int      IdVenta         { get; private set; }
    public int      IdAlmacen       { get; private set; }   // FK cross-módulo
    public DateOnly FechaDespacho   { get; private set; }
    public string?  Observacion     { get; private set; }
    public string   Estado          { get; private set; } = "PENDIENTE";
    public int?     IdUsuario       { get; private set; }
    public DateTime FechaRegistro   { get; private set; }

    // Navegación
    public Venta?                              VentaNav { get; private set; }
    public ICollection<DetalleOrdenDespacho>   Detalles { get; private set; } = [];

    private OrdenDespacho() { }

    public static OrdenDespacho Registrar(int idVenta, int idAlmacen, DateOnly fechaDespacho, string? observacion, int? idUsuario)
    {
        return new OrdenDespacho
        {
            IdVenta       = idVenta,
            IdAlmacen     = idAlmacen,
            FechaDespacho = fechaDespacho,
            Observacion   = observacion?.Trim(),
            Estado        = "PENDIENTE",
            IdUsuario     = idUsuario,
            FechaRegistro = DateTime.Now
        };
    }

    public void Despachar()
    {
        if (Estado != "PENDIENTE")
            throw new InvalidOperationException("Solo se puede despachar una orden en estado PENDIENTE.");
        Estado = "DESPACHADO";
    }

    public void Anular()
    {
        if (Estado == "DESPACHADO")
            throw new InvalidOperationException("No se puede anular una orden ya despachada.");
        Estado = "ANULADO";
    }
}
