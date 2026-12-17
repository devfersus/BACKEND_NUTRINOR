namespace NutriNor.Compras.Compra_.Web.Aplicacion.DTOs;

public record ActualizarCompraDTO(
    int                              IdProveedor,
    string                           TipoCompra,
    DateOnly                         FechaCompra,
    short                            IdTipoDocumentoCompra,
    string?                          NumeroDocumento,
    int                              IdMoneda,
    decimal                          TipoCambio,
    int                              IdAlmacen,
    string?                          GuiasRemision,
    DateOnly?                        FechaVencimiento,
    string?                          Observacion,
    decimal?                         SubtotalManual,
    List<RegistrarDetalleCompraDTO>  Detalles,
    List<RegistrarGastoCompraDTO>    Gastos);
