namespace NutriNor.Almacen.TomaInventario_.Web.Dominio.Excepciones;

public class TomaInventarioNoEncontradaException(int id)
    : Exception($"No se encontró la toma de inventario con id {id}.") { }
