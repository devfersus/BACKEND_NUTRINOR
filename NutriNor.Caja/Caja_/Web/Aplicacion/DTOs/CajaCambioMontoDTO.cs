namespace NutriNor.Caja.Caja_.Web.Aplicacion.DTOs;

public record CajaCambioMontoDTO(
    int      IdCajaCambioMonto,
    int      IdCaja,
    decimal  MontoOriginal,
    decimal  NuevoMonto,
    int?     IdUsuario,
    DateTime Fecha);
