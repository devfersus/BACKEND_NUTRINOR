namespace NutriNor.Api.Login_.Web.Dominio.Excepciones;

public class CredencialesInvalidasException(string mensaje = "Usuario o contraseña incorrectos.")
    : Exception(mensaje) { }
