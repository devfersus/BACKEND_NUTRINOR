namespace NutriNor.Compras.CreditoCompra_.Web.Aplicacion.DTOs;

public record CreditoCompraListadoDTO(
    int      Id,
    string   AsignarA,
    int?     IdProveedor,
    int?     IdEntidadFinanciera,
    decimal  Monto,
    decimal  MontoPagado,
    DateOnly FechaEmision,
    string   ModoPago,
    string   TipoLetra,
    short    NumeroLetras,
    string   Estado,
    DateTime FechaRegistro);
