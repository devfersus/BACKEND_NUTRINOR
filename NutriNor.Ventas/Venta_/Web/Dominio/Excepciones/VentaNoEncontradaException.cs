namespace NutriNor.Ventas.Venta_.Web.Dominio.Excepciones;

public class VentaNoEncontradaException(int id)
    : Exception($"La venta con id {id} no fue encontrada.") { }
