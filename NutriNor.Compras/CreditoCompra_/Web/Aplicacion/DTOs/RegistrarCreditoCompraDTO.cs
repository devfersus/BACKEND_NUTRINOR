namespace NutriNor.Compras.CreditoCompra_.Web.Aplicacion.DTOs;

public record RegistrarCreditoCompraDTO(
    string               AsignarA,
    int?                 IdProveedor,
    int?                 IdEntidadFinanciera,
    bool                 SinComprobante,
    decimal              Monto,
    int                  IdMoneda,
    decimal              TipoCambio,
    DateOnly             FechaEmision,
    string               ModoPago,
    string               TipoLetra,
    short                NumeroLetras,
    int?                 IdUsuario,
    List<int>            IdComprobantes,
    List<RegistrarLetraCreditoDTO> Letras);

public record RegistrarLetraCreditoDTO(
    short    NumeroLetra,
    string?  DocumentoReferencia,
    DateOnly FechaEmision,
    DateOnly FechaLimite,
    decimal  Importe);

public record ActualizarCreditoCompraDTO(
    string   ModoPago,
    string   TipoLetra,
    short    NumeroLetras,
    decimal  Monto,
    DateOnly FechaEmision);

/// <summary>Pago de una letra. IdMetodoPago por defecto 1 (efectivo); IdCuenta null = caja abierta del usuario.</summary>
public record PagarLetraCreditoDTO(
    int     IdLetra,
    decimal MontoPagado,
    int?    IdMetodoPago = null,
    int?    IdCuenta     = null);
