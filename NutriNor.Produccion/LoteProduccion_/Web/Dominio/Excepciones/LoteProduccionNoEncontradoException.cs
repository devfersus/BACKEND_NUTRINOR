namespace NutriNor.Produccion.LoteProduccion_.Web.Dominio.Excepciones;

public class LoteProduccionNoEncontradoException(int id)
    : Exception($"No se encontró el lote de producción con id {id}.") { }
