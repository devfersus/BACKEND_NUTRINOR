namespace NutriNor.Ventas.Venta_.Web.Aplicacion.DTOs;

public record RegistrarVentaDTO(
    short    IdTipoComprobante,
    int      IdSerie,
    string   Serie,
    int      IdCliente,
    int      IdMoneda,
    decimal  TipoCambio,
    int      IdAlmacen,
    int?     IdEmpleado,
    DateOnly FechaEmision,
    DateOnly? FechaVencimiento,
    short?   DiasCredito,
    bool     EsCredito,
    string?  Observacion,
    string?  NombreCliente,
    string?  DocumentoCliente,
    string?  DireccionCliente,
    string   OrigenVenta,
    bool     IgvIncluido,
    string   TipoImpresion,
    decimal  Subtotal,
    decimal  Igv,
    decimal  Isc,
    decimal  Icbper,
    decimal  DescuentoGlobal,
    decimal  DescuentoTotal,
    decimal  Total,
    short?   IdMotivoNotaCredito,
    int?     IdCaja,
    int?     IdUsuario,
    List<RegistrarDetalleVentaDTO> Detalles,
    List<RegistrarCuotaVentaDTO>   Cuotas);

public record RegistrarDetalleVentaDTO(
    short    NumeroItem,
    int      IdProducto,
    int      IdAlmacen,
    int      IdUnidadMedida,
    short    IdAfectacionIgv,
    decimal  Cantidad,
    decimal  CantidadBase,
    decimal  PrecioUnitario,
    char     TipoDescuento,
    decimal  ValorDescuento,
    decimal  Descuento,
    decimal? CostoUnitario,
    int?     IdProductoLote);

public record RegistrarCuotaVentaDTO(
    short    Numero,
    decimal  Monto,
    DateOnly FechaLimite);
