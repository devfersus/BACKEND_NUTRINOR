namespace NutriNor.Caja.Caja_.Web.Aplicacion.DTOs;

/// <summary>
/// Cierre de caja. El monto del sistema lo calcula la BD con los movimientos de la caja;
/// MontoSistema se acepta solo por compatibilidad y se ignora.
/// </summary>
public record CerrarCajaDTO(
    decimal  MontoContado,
    decimal? MontoSistema,
    string?  Observacion);
