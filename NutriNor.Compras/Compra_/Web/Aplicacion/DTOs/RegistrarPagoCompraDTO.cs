namespace NutriNor.Compras.Compra_.Web.Aplicacion.DTOs;

public record RegistrarPagoCompraDTO(
    int     IdMovimientoFinanciero,
    int     IdCompra,
    decimal Monto);
