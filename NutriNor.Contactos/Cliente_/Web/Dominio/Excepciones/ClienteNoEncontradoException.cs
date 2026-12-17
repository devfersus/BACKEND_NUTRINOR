namespace NutriNor.Contactos.Cliente_.Web.Dominio.Excepciones;

public class ClienteNoEncontradoException(int id)
    : Exception($"No se encontró el cliente con id {id}.") { }
