namespace NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.DTOs;

public record CuentaFinancieraListadoDTO(
    int     Id,
    string  Nombre,
    short   IdTipoCuenta,
    int     IdMoneda,
    string? NumeroCuenta,
    decimal SaldoActual,
    bool    Activo);
