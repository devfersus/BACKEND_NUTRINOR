namespace NutriNor.Compras.OrdenCompra_.Web.Dominio.Excepciones;

public class OrdenCompraNoEncontradaException(int id)
    : Exception($"Orden de compra con id {id} no encontrada.") { }
