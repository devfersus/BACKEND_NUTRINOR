namespace NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Excepciones;

public class MovimientoInventarioNoEncontradoException(int id)
    : Exception($"No se encontró el movimiento de inventario con id {id}.") { }
