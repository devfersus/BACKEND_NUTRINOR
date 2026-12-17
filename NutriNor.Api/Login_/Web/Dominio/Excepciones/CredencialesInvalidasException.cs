namespace NutriNor.Api.Login_.Web.Dominio.Excepciones;

public class CredencialesInvalidasException()
    : Exception("El nombre de usuario no existe o la cuenta está desactivada.") { }
