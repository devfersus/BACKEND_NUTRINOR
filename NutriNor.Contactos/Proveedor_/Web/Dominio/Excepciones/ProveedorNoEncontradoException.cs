namespace NutriNor.Contactos.Proveedor_.Web.Dominio.Excepciones;

public class ProveedorNoEncontradoException(int id)
    : Exception($"No se encontró el proveedor con id {id}.") { }
