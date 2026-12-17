namespace NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

/// <summary>
/// Registro del comprobante electrónico asociado a una venta. Mapea "comprobante_venta".
/// </summary>
public class ComprobanteVenta
{
    public int      Id                   { get; private set; }
    public int      IdVenta              { get; private set; }
    public short    IdTipoComprobante    { get; private set; }
    public int      IdSerie              { get; private set; }
    public string   NumeroComprobante    { get; private set; } = default!;
    public DateOnly FechaEmision         { get; private set; }
    public int      IdCliente            { get; private set; }  // FK cross-módulo
    public string?  DocumentoCliente     { get; private set; }
    public string?  NombreCliente        { get; private set; }
    public string?  DireccionCliente     { get; private set; }
    public bool     EsCredito            { get; private set; }
    public decimal  Total                { get; private set; }
    public string   EstadoSunat          { get; private set; } = "PENDIENTE";
    public int?     IdUsuario            { get; private set; }
    public DateTime FechaRegistro        { get; private set; }

    // Navegación
    public Venta? VentaNav { get; private set; }

    private ComprobanteVenta() { }

    public static ComprobanteVenta Crear(
        int      idVenta,
        short    idTipoComprobante,
        int      idSerie,
        string   numeroComprobante,
        DateOnly fechaEmision,
        int      idCliente,
        string?  documentoCliente,
        string?  nombreCliente,
        string?  direccionCliente,
        bool     esCredito,
        decimal  total,
        int?     idUsuario)
    {
        return new ComprobanteVenta
        {
            IdVenta           = idVenta,
            IdTipoComprobante = idTipoComprobante,
            IdSerie           = idSerie,
            NumeroComprobante = numeroComprobante,
            FechaEmision      = fechaEmision,
            IdCliente         = idCliente,
            DocumentoCliente  = documentoCliente?.Trim(),
            NombreCliente     = nombreCliente?.Trim(),
            DireccionCliente  = direccionCliente?.Trim(),
            EsCredito         = esCredito,
            Total             = total,
            EstadoSunat       = "PENDIENTE",
            IdUsuario         = idUsuario,
            FechaRegistro     = DateTime.Now
        };
    }

    public void ActualizarEstadoSunat(string estado)
    {
        var estados = new[] { "PENDIENTE", "ENVIADO", "ACEPTADO", "RECHAZADO", "ANULADO", "NO_APLICA" };
        if (!estados.Contains(estado))
            throw new ArgumentException($"Estado SUNAT inválido: {estado}.");
        EstadoSunat = estado;
    }
}
