namespace NutriNor.Api.Login_.Web.Dominio.Entidad;

/// <summary>
/// Entidad Usuario. Mapea la tabla "usuario" de PostgreSQL.
/// No tiene columna de contraseña; la autenticación es solo por nombre_usuario + activo.
/// </summary>
public class Usuario
{
    public int    IdUsuario     { get; private set; }
    public string Nombre        { get; private set; } = default!;
    public string NombreUsuario { get; private set; } = default!;
    public int?   IdEmpleado    { get; private set; }
    public bool   Activo        { get; private set; }
    public string Perfil        { get; private set; } = Perfiles.Vendedor;

    private Usuario() { }
}
