namespace NutriNor.Compras.CreditoCompra_.Web.Aplicacion.DTOs;

public record CreditoCompraDetalleDTO(
    int                                  Id,
    string                               AsignarA,
    int?                                 IdProveedor,
    int?                                 IdEntidadFinanciera,
    bool                                 SinComprobante,
    decimal                              Monto,
    int                                  IdMoneda,
    decimal                              TipoCambio,
    DateOnly                             FechaEmision,
    string                               ModoPago,
    string                               TipoLetra,
    short                                NumeroLetras,
    decimal                              MontoPagado,
    string                               Estado,
    int?                                 IdUsuario,
    DateTime                             FechaRegistro,
    List<CreditoCompraComprobanteDTO>    Comprobantes,
    List<LetraCreditoDTO>                Letras);

public record CreditoCompraComprobanteDTO(
    int Id,
    int IdCompra);

public record LetraCreditoDTO(
    int      Id,
    short    NumeroLetra,
    string?  DocumentoReferencia,
    DateOnly FechaEmision,
    DateOnly FechaLimite,
    decimal  Importe,
    decimal  MontoPagado,
    string   Estado);
