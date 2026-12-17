namespace NutriNor.Ventas.Venta_.Web.Aplicacion.DTOs;

public record PagoNotaCreditoDTO(
    int      Id,
    int      IdVenta,
    int      IdNotaCredito,
    decimal  Monto,
    DateOnly Fecha);

public record RegistrarPagoNotaCreditoDTO(
    int      IdVenta,
    int      IdNotaCredito,
    decimal  Monto,
    DateOnly Fecha);
