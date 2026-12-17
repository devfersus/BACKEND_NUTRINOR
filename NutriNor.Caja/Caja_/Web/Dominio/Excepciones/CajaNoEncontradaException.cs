namespace NutriNor.Caja.Caja_.Web.Dominio.Excepciones;

public class CajaNoEncontradaException(int id)
    : Exception($"No se encontró la caja con id {id}.") { }
