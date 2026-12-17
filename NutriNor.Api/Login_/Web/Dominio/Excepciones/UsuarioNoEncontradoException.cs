namespace NutriNor.Api.Login_.Web.Dominio.Excepciones;

public class UsuarioNoEncontradoException(int id)
    : Exception($"No se encontró el usuario con id {id}.") { }
