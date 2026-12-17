namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Excepciones;

public class ConciliacionNoEncontradaException(int id)
    : Exception($"No se encontró la conciliación con id {id}.") { }
