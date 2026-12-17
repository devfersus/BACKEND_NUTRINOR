using NutriNor.Ventas.Venta_.Web.Dominio.Excepciones;

namespace NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

/// <summary>
/// Entidad raíz agregada de Venta. Mapea la tabla "venta" de PostgreSQL.
/// Las columnas numero_comprobante y saldo_pendiente son GENERATED ALWAYS AS → solo lectura.
/// </summary>
public class Venta
{
    public int      Id                     { get; private set; }
    public short    IdTipoComprobante      { get; private set; }
    public int      IdSerie                { get; private set; }
    public string   Serie                  { get; private set; } = string.Empty;
    public int?     Numero                 { get; private set; }
    /// <summary>Columna GENERATED ALWAYS AS en BD. Solo lectura.</summary>
    public string   NumeroComprobante      { get; private set; } = string.Empty;
    public int      IdCliente              { get; private set; }   // FK cross-módulo
    public int      IdMoneda               { get; private set; }   // FK cross-módulo
    public decimal  TipoCambio             { get; private set; }
    public int      IdAlmacen              { get; private set; }   // FK cross-módulo
    public int?     IdEmpleado             { get; private set; }   // FK cross-módulo
    public DateTime FechaHora              { get; private set; }
    public DateOnly FechaEmision           { get; private set; }
    public DateOnly? FechaVencimiento      { get; private set; }
    public short?   DiasCredito            { get; private set; }
    public bool     EsCredito              { get; private set; }
    public string?  Observacion            { get; private set; }
    public string?  NombreCliente          { get; private set; }
    public string?  DocumentoCliente       { get; private set; }
    public string?  DireccionCliente       { get; private set; }
    public string   OrigenVenta            { get; private set; } = "DIRECTA";
    public bool     IgvIncluido            { get; private set; } = true;
    public string   TipoImpresion          { get; private set; } = "TICKET";
    public decimal  Subtotal               { get; private set; }
    public decimal  Igv                    { get; private set; }
    public decimal  Isc                    { get; private set; }
    public decimal  Icbper                 { get; private set; }
    public decimal  DescuentoGlobal        { get; private set; }
    public decimal  DescuentoTotal         { get; private set; }
    public decimal  Total                  { get; private set; }
    public decimal  MontoPagado            { get; private set; }
    /// <summary>Columna GENERATED ALWAYS AS en BD. Solo lectura.</summary>
    public decimal  SaldoPendiente         { get; private set; }
    public short?   IdMotivoNotaCredito    { get; private set; }
    public string   Estado                 { get; private set; } = "GUARDADA";
    public int?     IdCaja                 { get; private set; }   // FK cross-módulo
    public int?     IdUsuario              { get; private set; }
    public DateTime? FechaEliminacion      { get; private set; }

    // Navegación
    public ICollection<DetalleVenta>     Detalles     { get; private set; } = [];
    public ICollection<CuotaVenta>       Cuotas       { get; private set; } = [];
    public ICollection<ComprobanteVenta> Comprobantes { get; private set; } = [];
    public ICollection<OrdenDespacho>    Despachos    { get; private set; } = [];

    private Venta() { }

    public static Venta Registrar(
        short    idTipoComprobante,
        int      idSerie,
        string   serie,
        int      idCliente,
        int      idMoneda,
        decimal  tipoCambio,
        int      idAlmacen,
        int?     idEmpleado,
        DateOnly fechaEmision,
        DateOnly? fechaVencimiento,
        short?   diasCredito,
        bool     esCredito,
        string?  observacion,
        string?  nombreCliente,
        string?  documentoCliente,
        string?  direccionCliente,
        string   origenVenta,
        bool     igvIncluido,
        string   tipoImpresion,
        decimal  subtotal,
        decimal  igv,
        decimal  isc,
        decimal  icbper,
        decimal  descuentoGlobal,
        decimal  descuentoTotal,
        decimal  total,
        short?   idMotivoNotaCredito,
        int?     idCaja,
        int?     idUsuario)
    {
        if (total < 0)
            throw new VentaExcepcionDominio("El total de la venta no puede ser negativo.");

        return new Venta
        {
            IdTipoComprobante   = idTipoComprobante,
            IdSerie             = idSerie,
            Serie               = serie,
            IdCliente           = idCliente,
            IdMoneda            = idMoneda,
            TipoCambio          = tipoCambio,
            IdAlmacen           = idAlmacen,
            IdEmpleado          = idEmpleado,
            FechaHora           = DateTime.Now,
            FechaEmision        = fechaEmision,
            FechaVencimiento    = fechaVencimiento,
            DiasCredito         = diasCredito,
            EsCredito           = esCredito,
            Observacion         = observacion?.Trim(),
            NombreCliente       = nombreCliente?.Trim(),
            DocumentoCliente    = documentoCliente?.Trim(),
            DireccionCliente    = direccionCliente?.Trim(),
            OrigenVenta         = origenVenta,
            IgvIncluido         = igvIncluido,
            TipoImpresion       = tipoImpresion,
            Subtotal            = subtotal,
            Igv                 = igv,
            Isc                 = isc,
            Icbper              = icbper,
            DescuentoGlobal     = descuentoGlobal,
            DescuentoTotal      = descuentoTotal,
            Total               = total,
            MontoPagado         = 0,
            IdMotivoNotaCredito = idMotivoNotaCredito,
            Estado              = "GUARDADA",
            IdCaja              = idCaja,
            IdUsuario           = idUsuario
        };
    }

    public void AsignarNumero(int numero)
    {
        if (Numero.HasValue)
            throw new VentaExcepcionDominio("La venta ya tiene un número asignado.");
        Numero = numero;
    }

    public void AplicarPago(decimal monto)
    {
        if (monto <= 0)
            throw new VentaExcepcionDominio("El monto del pago debe ser mayor a cero.");
        MontoPagado += monto;
        if (MontoPagado >= Total) Estado = "PAGADO";
        else if (Estado == "GUARDADA") Estado = "PENDIENTE";
    }

    public void MarcarPendiente()
    {
        if (Estado != "GUARDADA")
            throw new VentaExcepcionDominio("Solo se puede marcar como pendiente una venta en estado GUARDADA.");
        Estado = "PENDIENTE";
    }

    public void EliminarLogico()
    {
        if (Estado == "ELIMINADA")
            throw new VentaExcepcionDominio("La venta ya se encuentra eliminada.");
        Estado           = "ELIMINADA";
        FechaEliminacion = DateTime.Now;
    }

    public void ActualizarTotales(decimal subtotal, decimal igv, decimal isc, decimal icbper,
        decimal descuentoGlobal, decimal descuentoTotal, decimal total)
    {
        Subtotal        = subtotal;
        Igv             = igv;
        Isc             = isc;
        Icbper          = icbper;
        DescuentoGlobal = descuentoGlobal;
        DescuentoTotal  = descuentoTotal;
        Total           = total;
    }
}
