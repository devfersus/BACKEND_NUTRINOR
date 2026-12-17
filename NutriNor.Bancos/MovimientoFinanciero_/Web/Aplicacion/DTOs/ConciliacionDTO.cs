namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.DTOs;

public record ConciliacionListadoDTO(
    int      Id,
    int      IdCuenta,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    decimal  SaldoBanco,
    decimal  SaldoSistema,
    decimal  Diferencia,
    string   Estado);

public record ConciliacionDetalleDTO(
    int      Id,
    int      IdCuenta,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    decimal  SaldoBanco,
    decimal  SaldoSistema,
    decimal  Diferencia,
    string   Estado,
    DateTime FechaRegistro,
    int?     IdUsuario);

public record RegistrarConciliacionDTO(
    int      IdCuenta,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    decimal  SaldoBanco,
    decimal  SaldoSistema,
    int?     IdUsuario = null);

public record ActualizarConciliacionDTO(
    decimal SaldoBanco,
    decimal SaldoSistema);
