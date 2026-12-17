namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.DTOs;

public record MovimientoFinancieroListadoDTO(
    int      Id,
    bool     EsIngreso,
    int?     IdCuenta,
    int      IdConcepto,
    short    IdMetodoPago,
    int      IdMoneda,
    decimal  Monto,
    DateTime Fecha,
    string?  Glosa,
    bool     Eliminado);
