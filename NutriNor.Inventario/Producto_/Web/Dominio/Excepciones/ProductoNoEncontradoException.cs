namespace NutriNor.Inventario.Producto_.Web.Dominio.Excepciones;

public class ProductoNoEncontradoException(int id)
    : Exception($"El producto con id {id} no fue encontrado.") { }
