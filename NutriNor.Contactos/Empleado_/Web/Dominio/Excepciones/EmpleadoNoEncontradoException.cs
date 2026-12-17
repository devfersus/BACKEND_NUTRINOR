namespace NutriNor.Contactos.Empleado_.Web.Dominio.Excepciones;

public class EmpleadoNoEncontradoException(int id)
    : Exception($"No se encontró el empleado con id {id}.") { }
