namespace NutriNor.Inventario.Bonificacion_.Web.Dominio.Excepciones;

public class BonificacionNoEncontradaException(int id)
    : Exception($"La bonificación con id {id} no fue encontrada.") { }
