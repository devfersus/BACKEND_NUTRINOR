namespace NutriNor.Caja.Caja_.Web.Aplicacion.DTOs;

public record CajaDetalleDTO(
    int      IdCaja,
    int      IdUsuario,
    int?     IdEmpleado,
    int      IdCuenta,
    int?     IdCajaAnterior,
    DateTime FechaApertura,
    DateTime? FechaCierre,
    decimal  MontoAnterior,
    decimal  MontoInicial,
    decimal? MontoSistema,
    decimal? MontoContado,
    decimal? Diferencia,
    int?     IdMovimientoApertura,
    int?     IdMovimientoAjuste,
    string   Estado,
    string?  Observacion,
    IReadOnlyList<CajaCambioMontoDTO> CambiosMonto);
