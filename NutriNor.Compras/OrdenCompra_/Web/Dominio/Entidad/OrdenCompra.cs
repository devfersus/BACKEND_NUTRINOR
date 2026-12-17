using NutriNor.Compras.OrdenCompra_.Web.Dominio.Excepciones;

namespace NutriNor.Compras.OrdenCompra_.Web.Dominio.Entidad;

/// <summary>
/// Encabezado de orden de compra. Mapea la tabla "orden_compra".
/// El campo numero_comprobante es GENERATED ALWAYS AS (serie || '-' || lpad(correlativo::text,8,'0')) STORED.
/// </summary>
public class OrdenCompra
{
    public int       Id                 { get; private set; }
    public string    Serie              { get; private set; } = "OC01";
    public int       Correlativo        { get; private set; }
    public string?   NumeroComprobante  { get; private set; }   // GENERATED → ValueGeneratedOnAddOrUpdate
    public int       IdProveedor        { get; private set; }
    public DateOnly  FechaOrden         { get; private set; }
    public int       IdMoneda           { get; private set; } = 1;
    public decimal   TipoCambio         { get; private set; } = 1m;
    public int       IdAlmacen          { get; private set; } = 1;
    public string?   Observacion        { get; private set; }
    public decimal   Subtotal           { get; private set; }
    public decimal   Igv                { get; private set; }
    public decimal   Total              { get; private set; }
    public string    Estado             { get; private set; } = "PENDIENTE";
    public int?      IdCompra           { get; private set; }
    public int?      IdUsuario          { get; private set; }
    public DateTime  FechaRegistro      { get; private set; }
    public DateTime? FechaEliminacion   { get; private set; }

    // Navegación
    public ICollection<DetalleOrdenCompra> Detalles { get; private set; } = [];

    private OrdenCompra() { }

    public static OrdenCompra Registrar(
        int      idProveedor,
        DateOnly fechaOrden,
        int      idMoneda,
        decimal  tipoCambio,
        int      idAlmacen,
        string?  observacion,
        int?     idUsuario,
        string   serie = "OC01")
    {
        ValidarTipoCambio(tipoCambio);
        return new OrdenCompra
        {
            Serie          = serie,
            IdProveedor    = idProveedor,
            FechaOrden     = fechaOrden,
            IdMoneda       = idMoneda,
            TipoCambio     = tipoCambio,
            IdAlmacen      = idAlmacen,
            Observacion    = observacion?.Trim(),
            Subtotal       = 0m,
            Igv            = 0m,
            Total          = 0m,
            Estado         = "PENDIENTE",
            IdUsuario      = idUsuario,
            FechaRegistro  = DateTime.Now
        };
    }

    public void Actualizar(
        int      idProveedor,
        DateOnly fechaOrden,
        int      idMoneda,
        decimal  tipoCambio,
        int      idAlmacen,
        string?  observacion)
    {
        ValidarEstadoEditable();
        ValidarTipoCambio(tipoCambio);
        IdProveedor = idProveedor;
        FechaOrden  = fechaOrden;
        IdMoneda    = idMoneda;
        TipoCambio  = tipoCambio;
        IdAlmacen   = idAlmacen;
        Observacion = observacion?.Trim();
    }

    public void ActualizarTotales(decimal subtotal, decimal igv, decimal total)
    {
        Subtotal = subtotal;
        Igv      = igv;
        Total    = total;
    }

    public void Concretar(int idCompra)
    {
        if (Estado != "PENDIENTE")
            throw new OrdenCompraExcepcionDominio("Solo se puede concretar una orden en estado PENDIENTE.");
        Estado   = "CONCRETADO";
        IdCompra = idCompra;
    }

    public void Eliminar()
    {
        if (Estado == "CONCRETADO")
            throw new OrdenCompraExcepcionDominio("No se puede eliminar una orden ya concretada.");
        Estado           = "ELIMINADO";
        FechaEliminacion = DateTime.Now;
    }

    private void ValidarEstadoEditable()
    {
        if (Estado != "PENDIENTE")
            throw new OrdenCompraExcepcionDominio("Solo se puede modificar una orden en estado PENDIENTE.");
    }

    private static void ValidarTipoCambio(decimal tipoCambio)
    {
        if (tipoCambio <= 0)
            throw new OrdenCompraExcepcionDominio("El tipo de cambio debe ser mayor a cero.");
    }
}
