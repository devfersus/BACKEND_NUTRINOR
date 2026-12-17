namespace NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.DTOs;

public record BilleteraDigitalDTO(int Id, int IdCuenta, string NumeroCelular, string? Titular);

public record RegistrarBilleteraDigitalDTO(int IdCuenta, string NumeroCelular, string? Titular);

public record ActualizarBilleteraDigitalDTO(string NumeroCelular, string? Titular);
