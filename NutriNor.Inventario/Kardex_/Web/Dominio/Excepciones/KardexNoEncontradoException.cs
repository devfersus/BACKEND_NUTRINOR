namespace NutriNor.Inventario.Kardex_.Web.Dominio.Excepciones;

public class KardexNoEncontradoException(int id)
    : Exception($"El registro de kardex con id {id} no fue encontrado.") { }
