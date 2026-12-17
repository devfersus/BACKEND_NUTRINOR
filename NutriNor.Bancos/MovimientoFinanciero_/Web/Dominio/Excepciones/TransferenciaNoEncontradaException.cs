namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Excepciones;

public class TransferenciaNoEncontradaException(int id)
    : Exception($"No se encontró la transferencia con id {id}.") { }
