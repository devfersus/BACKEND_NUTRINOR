namespace NutriNor.Compras.Compra_.Web.Dominio.Excepciones;

public class CompraNoEncontradaException(int id)
    : Exception($"Compra con id {id} no encontrada.") { }
