namespace NutriNor.Caja.Caja_.Web.Aplicacion.DTOs;

public record CajaListadoDTO(
    int      IdCaja,
    int      IdUsuario,
    int?     IdEmpleado,
    int      IdCuenta,
    DateTime FechaApertura,
    DateTime? FechaCierre,
    decimal  MontoInicial,
    decimal? MontoSistema,
    decimal? MontoContado,
    decimal? Diferencia,
    string   Estado);
