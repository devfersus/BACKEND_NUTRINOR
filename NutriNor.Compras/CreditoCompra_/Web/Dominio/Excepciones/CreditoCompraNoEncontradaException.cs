namespace NutriNor.Compras.CreditoCompra_.Web.Dominio.Excepciones;

public class CreditoCompraNoEncontradaException(int id)
    : Exception($"Crédito de compra con id {id} no encontrado.") { }
