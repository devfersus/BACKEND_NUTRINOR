namespace NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.DTOs;

public record CuentaFinancieraDetalleDTO(
    int      Id,
    string   Nombre,
    short    IdTipoCuenta,
    int      IdMoneda,
    string?  NumeroCuenta,
    decimal  SaldoInicial,
    decimal  SaldoActual,
    bool     Activo,
    BilleteraDigitalDTO? Billetera);
