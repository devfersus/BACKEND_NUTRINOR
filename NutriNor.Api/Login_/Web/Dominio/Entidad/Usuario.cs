namespace NutriNor.Api.Login_.Web.Dominio.Entidad;

/// <summary>
/// Entidad Usuario. Mapea la tabla "usuario" de PostgreSQL.
/// De la contraseña solo se guarda el hash (bcrypt).
/// </summary>
public class Usuario
{
    public int    IdUsuario     { get; private set; }
    public string Nombre        { get; private set; } = default!;
    public string NombreUsuario { get; private set; } = default!;
    public int?   IdEmpleado    { get; private set; }
    public bool   Activo        { get; private set; }
    public string Perfil        { get; private set; } = Perfiles.Vendedor;

    public string? ClaveHash    { get; private set; }

    /// <summary>La puso un administrador: la persona debe cambiarla al ingresar.</summary>
    public bool   ClaveTemporal { get; private set; } = true;

    private Usuario() { }

    public static Usuario Crear(string nombre, string nombreUsuario, string perfil, string clave)
    {
        var usuario = new Usuario { NombreUsuario = Texto(nombreUsuario, 40, "nombre de usuario") };
        usuario.Actualizar(nombre, perfil, activo: true);
        usuario.AsignarClave(clave, temporal: true);
        return usuario;
    }

    public void Actualizar(string nombre, string perfil, bool activo)
    {
        if (perfil is not (Perfiles.Administrador or Perfiles.Vendedor))
            throw new ArgumentException("El perfil debe ser ADMINISTRADOR o VENDEDOR.");
        Nombre = Texto(nombre, 120, "nombre");
        Perfil = perfil;
        Activo = activo;
    }

    public void AsignarClave(string? clave, bool temporal)
    {
        // bcrypt solo toma en cuenta los primeros 72 bytes
        if (clave is null || clave.Length < 8 || System.Text.Encoding.UTF8.GetByteCount(clave) > 72)
            throw new ArgumentException("La contraseña debe tener entre 8 y 72 caracteres.");
        if (string.Equals(clave, NombreUsuario, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("La contraseña no puede ser igual al nombre de usuario.");
        if (!temporal && ClaveCorrecta(clave))
            throw new ArgumentException("La contraseña nueva debe ser distinta de la actual.");
        ClaveHash     = BCrypt.Net.BCrypt.HashPassword(clave, 11);
        ClaveTemporal = temporal;
    }

    public bool ClaveCorrecta(string? clave) =>
        !string.IsNullOrEmpty(clave) && ClaveHash is not null && BCrypt.Net.BCrypt.Verify(clave, ClaveHash);

    private static string Texto(string? valor, int largo, string campo)
    {
        valor = valor?.Trim();
        if (string.IsNullOrEmpty(valor) || valor.Length > largo)
            throw new ArgumentException($"El {campo} es obligatorio y admite hasta {largo} caracteres.");
        return valor;
    }
}
