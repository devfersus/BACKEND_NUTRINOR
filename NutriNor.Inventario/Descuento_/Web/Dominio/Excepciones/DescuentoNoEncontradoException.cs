namespace NutriNor.Inventario.Descuento_.Web.Dominio.Excepciones;

public class DescuentoNoEncontradoException(int id)
    : Exception($"El descuento con id {id} no fue encontrado.") { }
