namespace NutriNor.Compras.Compra_.Web.Aplicacion.DTOs;

public record CompraDetalleDTO(
    int                        Id,
    int                        IdProveedor,
    string                     TipoCompra,
    DateOnly                   FechaCompra,
    short                      IdTipoDocumentoCompra,
    string?                    NumeroDocumento,
    int                        IdMoneda,
    decimal                    TipoCambio,
    int                        IdAlmacen,
    string?                    GuiasRemision,
    DateOnly?                  FechaVencimiento,
    string?                    Observacion,
    string?                    ArchivoAdjunto,
    decimal                    Subtotal,
    decimal?                   SubtotalManual,
    decimal                    Igv,
    decimal                    TotalGastos,
    decimal                    Total,
    decimal                    MontoPagado,
    decimal                    SaldoPendiente,
    string                     Estado,
    bool                       StockAplicado,
    bool                       Verificado,
    DateTime?                  FechaVerificacion,
    int?                       IdOrdenCompra,
    int?                       IdCompraOrigen,
    int?                       IdUsuario,
    DateTime                   FechaRegistro,
    DateTime?                  FechaEliminacion,
    List<DetalleCompraDTO>     Detalles,
    List<GastoCompraDTO>       Gastos,
    List<PagoCompraDTO>        Pagos);

public record DetalleCompraDTO(
    int      Id,
    short    NumeroItem,
    int      IdProducto,
    int      IdUnidadMedida,
    decimal  Cantidad,
    decimal  CantidadBase,
    decimal  Importe,
    string   TipoIgv,
    decimal  ValorCompra,
    decimal  Impuesto,
    decimal  PrecioUnitario,
    decimal  Gasto,
    decimal  CostoUnitario,
    bool     EsRegalo,
    string?  CodigoLote,
    DateOnly? FechaVencimiento,
    int?     IdProductoLote,
    decimal? PrecioVenta,
    decimal? PorcentajeIncremento,
    List<DetalleCompraPrecioUnidadDTO> PreciosUnidad);

public record DetalleCompraPrecioUnidadDTO(
    int     Id,
    int     IdUnidadMedida,
    decimal PrecioVenta);

public record GastoCompraDTO(
    int     Id,
    int     IdConcepto,
    decimal Monto,
    string? Nota);

public record PagoCompraDTO(
    int     Id,
    int     IdMovimientoFinanciero,
    decimal Monto);
