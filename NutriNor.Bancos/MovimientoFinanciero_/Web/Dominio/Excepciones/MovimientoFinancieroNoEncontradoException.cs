namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Excepciones;

public class MovimientoFinancieroNoEncontradoException(int id)
    : Exception($"No se encontró el movimiento financiero con id {id}.") { }
