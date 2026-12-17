namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.DTOs;

/// <summary>
/// Los movimientos financieros generalmente no se editan; este DTO cubre ajustes puntuales de glosa/descripción.
/// </summary>
public record ActualizarMovimientoFinancieroDTO(
    string? Glosa,
    string? Descripcion,
    string? TipoRecibo,
    string? NumeroRecibo);
