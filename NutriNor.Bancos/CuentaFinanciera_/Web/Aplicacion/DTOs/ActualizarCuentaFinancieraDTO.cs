namespace NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.DTOs;

public record ActualizarCuentaFinancieraDTO(
    string  Nombre,
    short   IdTipoCuenta,
    int     IdMoneda,
    string? NumeroCuenta,
    bool    Activo);
