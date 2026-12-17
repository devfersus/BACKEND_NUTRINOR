namespace NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Excepciones;

public class CuentaFinancieraNoEncontradaException(int id)
    : Exception($"No se encontró la cuenta financiera con id {id}.") { }
