namespace NutriNor.Compras.Compra_.Web.Aplicacion.DTOs;

/// <summary>Datos para registrar (confirmar) una compra en borrador. El pago es obligatorio si la compra es al contado.</summary>
public record ConfirmarCompraDTO(int? IdMetodoPago, int? IdCuenta);

/// <summary>Pago de una compra registrada. IdCuenta null = efectivo de la caja abierta.</summary>
public record PagarCompraDTO(decimal Monto, int IdMetodoPago, int? IdCuenta, string? Glosa);
