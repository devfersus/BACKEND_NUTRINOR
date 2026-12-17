namespace NutriNor.Ventas.Venta_.Web.Aplicacion.DTOs;

/// <summary>Cobro de una venta emitida. IdCuenta null = efectivo en la caja abierta del usuario.</summary>
public record RegistrarCobroVentaDTO(decimal Monto, int IdMetodoPago, int? IdCuenta, string? Glosa);
