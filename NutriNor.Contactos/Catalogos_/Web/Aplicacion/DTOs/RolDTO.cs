namespace NutriNor.Contactos.Catalogos_.Web.Aplicacion.DTOs;

public record RolDTO(int Id, string Nombre, bool Activo);

public record RegistrarRolDTO(string Nombre);
public record ActualizarRolDTO(string Nombre, bool Activo);
