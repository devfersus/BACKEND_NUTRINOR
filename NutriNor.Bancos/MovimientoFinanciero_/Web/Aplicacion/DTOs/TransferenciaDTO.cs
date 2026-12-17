namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.DTOs;

public record TransferenciaListadoDTO(
    int      Id,
    int?     IdCuentaOrigen,
    int      IdCuentaDestino,
    decimal  MontoSalida,
    decimal  MontoLlegada,
    DateOnly Fecha,
    string?  Glosa);

public record TransferenciaDetalleDTO(
    int      Id,
    int?     IdCuentaOrigen,
    int      IdCuentaDestino,
    decimal  MontoSalida,
    decimal  MontoLlegada,
    DateOnly Fecha,
    string?  Glosa,
    int?     IdCaja,
    int?     IdUsuario);

public record RegistrarTransferenciaDTO(
    int?     IdCuentaOrigen,
    int      IdCuentaDestino,
    decimal  MontoSalida,
    decimal  MontoLlegada,
    DateOnly Fecha,
    string?  Glosa     = null,
    int?     IdCaja    = null,
    int?     IdUsuario = null);
