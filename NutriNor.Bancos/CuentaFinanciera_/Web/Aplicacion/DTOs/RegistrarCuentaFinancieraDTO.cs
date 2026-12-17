namespace NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.DTOs;

public record RegistrarCuentaFinancieraDTO(
    string  Nombre,
    short   IdTipoCuenta,
    int     IdMoneda      = 1,
    string? NumeroCuenta  = null,
    decimal SaldoInicial  = 0m);
