using NutriNor.Compras.Compra_.Web.Dominio.Excepciones;

namespace NutriNor.Compras.Compra_.Web.Dominio.Entidad;

/// <summary>
/// Encabezado de compra. Mapea la tabla "compra".
/// saldo_pendiente es GENERATED ALWAYS AS (total - monto_pagado) STORED → ValueGeneratedOnAddOrUpdate().
/// </summary>
public class Compra
{
    public int       Id                   { get; private set; }
    public int       IdProveedor          { get; private set; }
    public string    TipoCompra           { get; private set; } = "CONTADO";
    public DateOnly  FechaCompra          { get; private set; }
    public short     IdTipoDocumentoCompra { get; private set; } = 1;
    public string?   NumeroDocumento      { get; private set; }
    public int       IdMoneda             { get; private set; } = 1;
    public decimal   TipoCambio           { get; private set; } = 1m;
    public int       IdAlmacen            { get; private set; } = 1;
    public string?   GuiasRemision        { get; private set; }
    public DateOnly? FechaVencimiento     { get; private set; }
    public string?   Observacion          { get; private set; }
    public string?   ArchivoAdjunto       { get; private set; }
    public decimal   Subtotal             { get; private set; }
    public decimal?  SubtotalManual       { get; private set; }
    public decimal   Igv                  { get; private set; }
    public decimal   TotalGastos          { get; private set; }
    public decimal   Total                { get; private set; }
    public decimal   MontoPagado          { get; private set; }
    public decimal   SaldoPendiente       { get; private set; }   // GENERATED → ValueGeneratedOnAddOrUpdate
    public string    Estado               { get; private set; } = "BORRADOR";
    public bool      StockAplicado        { get; private set; }
    public bool      Verificado           { get; private set; }
    public DateTime? FechaVerificacion    { get; private set; }
    public int?      IdOrdenCompra        { get; private set; }
    public int?      IdCompraOrigen       { get; private set; }
    public int?      IdUsuario            { get; private set; }
    public DateTime  FechaRegistro        { get; private set; }
    public DateTime? FechaEliminacion     { get; private set; }

    // Navegación
    public ICollection<DetalleCompra> Detalles { get; private set; } = [];
    public ICollection<GastoCompra>   Gastos   { get; private set; } = [];
    public ICollection<PagoCompra>    Pagos    { get; private set; } = [];

    private Compra() { }

    public static Compra Registrar(
        int      idProveedor,
        string   tipoCompra,
        DateOnly fechaCompra,
        short    idTipoDocumentoCompra,
        string?  numeroDocumento,
        int      idMoneda,
        decimal  tipoCambio,
        int      idAlmacen,
        string?  guiasRemision,
        DateOnly? fechaVencimiento,
        string?  observacion,
        int?     idOrdenCompra,
        int?     idCompraOrigen,
        int?     idUsuario)
    {
        ValidarTipoCompra(tipoCompra);
        ValidarTipoCambio(tipoCambio);
        return new Compra
        {
            IdProveedor           = idProveedor,
            TipoCompra            = tipoCompra,
            FechaCompra           = fechaCompra,
            IdTipoDocumentoCompra = idTipoDocumentoCompra,
            NumeroDocumento       = numeroDocumento?.Trim(),
            IdMoneda              = idMoneda,
            TipoCambio            = tipoCambio,
            IdAlmacen             = idAlmacen,
            GuiasRemision         = guiasRemision?.Trim(),
            FechaVencimiento      = fechaVencimiento,
            Observacion           = observacion?.Trim(),
            Subtotal              = 0m,
            Igv                   = 0m,
            TotalGastos           = 0m,
            Total                 = 0m,
            MontoPagado           = 0m,
            Estado                = "BORRADOR",
            StockAplicado         = false,
            Verificado            = false,
            IdOrdenCompra         = idOrdenCompra,
            IdCompraOrigen        = idCompraOrigen,
            IdUsuario             = idUsuario,
            FechaRegistro         = DateTime.Now
        };
    }

    public void Actualizar(
        int      idProveedor,
        string   tipoCompra,
        DateOnly fechaCompra,
        short    idTipoDocumentoCompra,
        string?  numeroDocumento,
        int      idMoneda,
        decimal  tipoCambio,
        int      idAlmacen,
        string?  guiasRemision,
        DateOnly? fechaVencimiento,
        string?  observacion,
        decimal? subtotalManual)
    {
        ValidarEstadoEditable();
        ValidarTipoCompra(tipoCompra);
        ValidarTipoCambio(tipoCambio);

        IdProveedor           = idProveedor;
        TipoCompra            = tipoCompra;
        FechaCompra           = fechaCompra;
        IdTipoDocumentoCompra = idTipoDocumentoCompra;
        NumeroDocumento       = numeroDocumento?.Trim();
        IdMoneda              = idMoneda;
        TipoCambio            = tipoCambio;
        IdAlmacen             = idAlmacen;
        GuiasRemision         = guiasRemision?.Trim();
        FechaVencimiento      = fechaVencimiento;
        Observacion           = observacion?.Trim();
        SubtotalManual        = subtotalManual;
    }

    public void ActualizarTotales(decimal subtotal, decimal igv, decimal totalGastos, decimal total)
    {
        Subtotal    = subtotal;
        Igv         = igv;
        TotalGastos = totalGastos;
        Total       = total;
    }

    public void ActualizarArchivoAdjunto(string? ruta) => ArchivoAdjunto = ruta;

    public void AplicarPago(decimal montoPagado)
    {
        if (montoPagado < 0)
            throw new CompraExcepcionDominio("El monto pagado no puede ser negativo.");
        MontoPagado = montoPagado;
        if (MontoPagado >= Total && Total > 0)
            Estado = "PAGADO";
    }

    public void Verificar()
    {
        Verificado        = true;
        FechaVerificacion = DateTime.Now;
    }

    public void AplicarStock() => StockAplicado = true;

    public void CambiarEstado(string nuevoEstado)
    {
        string[] validos = ["BORRADOR", "PENDIENTE", "PAGADO", "ELIMINADO"];
        if (!validos.Contains(nuevoEstado))
            throw new CompraExcepcionDominio($"Estado inválido: {nuevoEstado}.");
        Estado = nuevoEstado;
    }

    public void Eliminar()
    {
        if (StockAplicado)
            throw new CompraExcepcionDominio("No se puede eliminar una compra con stock ya aplicado.");
        Estado           = "ELIMINADO";
        FechaEliminacion = DateTime.Now;
    }

    private void ValidarEstadoEditable()
    {
        if (Estado == "ELIMINADO")
            throw new CompraExcepcionDominio("No se puede modificar una compra eliminada.");
    }

    private static void ValidarTipoCompra(string tipo)
    {
        if (tipo != "CONTADO" && tipo != "CREDITO")
            throw new CompraExcepcionDominio("El tipo de compra debe ser CONTADO o CREDITO.");
    }

    private static void ValidarTipoCambio(decimal tipoCambio)
    {
        if (tipoCambio <= 0)
            throw new CompraExcepcionDominio("El tipo de cambio debe ser mayor a cero.");
    }
}
