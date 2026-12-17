using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Contactos.Empleado_.Web.Dominio.Excepciones;

namespace NutriNor.Contactos.Empleado_.Web.Dominio.Entidad;

/// <summary>
/// Entidad Empleado. Mapea la tabla "empleado" de PostgreSQL.
/// nombre_completo es una columna GENERATED: EF la mapea como computed (no la escribe).
/// </summary>
public class Empleado
{
    public int       Id               { get; private set; }
    public string    Nombres          { get; private set; } = default!;
    public string?   Apellidos        { get; private set; }
    public string    NombreCompleto   { get; private set; } = default!; // GENERATED
    public string?   NumeroDocumento  { get; private set; }
    public string?   Direccion        { get; private set; }
    public string?   Correo           { get; private set; }
    public string?   Telefono         { get; private set; }
    public int       IdRol            { get; private set; }
    public DateOnly? FechaNacimiento  { get; private set; }
    public char?     Sexo             { get; private set; }
    public string?   Imagen           { get; private set; }
    public string?   Slug             { get; private set; }
    public bool      Activo           { get; private set; } = true;
    public DateTime  FechaRegistro    { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }

    // Navegación
    public Rol? RolNav { get; private set; }

    private Empleado() { }

    public static Empleado Registrar(
        string   nombres,
        string?  apellidos,
        string?  numeroDocumento,
        string?  direccion,
        string?  correo,
        string?  telefono,
        int      idRol,
        DateOnly? fechaNacimiento,
        char?    sexo)
    {
        ValidarNombres(nombres);
        ValidarSexo(sexo);

        return new Empleado
        {
            Nombres         = nombres.Trim(),
            Apellidos       = apellidos?.Trim(),
            NumeroDocumento = numeroDocumento?.Trim(),
            Direccion       = direccion?.Trim(),
            Correo          = correo?.Trim().ToLowerInvariant(),
            Telefono        = telefono?.Trim(),
            IdRol           = idRol,
            FechaNacimiento = fechaNacimiento,
            Sexo            = sexo,
            Activo          = true,
            FechaRegistro   = DateTime.Now
        };
    }

    public void Actualizar(
        string   nombres,
        string?  apellidos,
        string?  numeroDocumento,
        string?  direccion,
        string?  correo,
        string?  telefono,
        int      idRol,
        DateOnly? fechaNacimiento,
        char?    sexo,
        string?  imagen)
    {
        ValidarNombres(nombres);
        ValidarSexo(sexo);

        Nombres         = nombres.Trim();
        Apellidos       = apellidos?.Trim();
        NumeroDocumento = numeroDocumento?.Trim();
        Direccion       = direccion?.Trim();
        Correo          = correo?.Trim().ToLowerInvariant();
        Telefono        = telefono?.Trim();
        IdRol           = idRol;
        FechaNacimiento = fechaNacimiento;
        Sexo            = sexo;
        Imagen          = imagen;
    }

    public void ActualizarImagen(string? rutaImagen) => Imagen = rutaImagen;

    public void EliminarLogico()
    {
        Activo           = false;
        FechaEliminacion = DateTime.Now;
    }

    public void Restaurar()
    {
        Activo           = true;
        FechaEliminacion = null;
    }

    // ── Validaciones de dominio ──────────────────────────────────────────
    private static void ValidarNombres(string nombres)
    {
        if (string.IsNullOrWhiteSpace(nombres))
            throw new EmpleadoExcepcionDominio("El nombre del empleado no puede estar vacío.");
        if (nombres.Length > 100)
            throw new EmpleadoExcepcionDominio("El nombre no puede superar los 100 caracteres.");
    }

    private static void ValidarSexo(char? sexo)
    {
        if (sexo is not null && sexo != 'M' && sexo != 'F' && sexo != 'O')
            throw new EmpleadoExcepcionDominio("El sexo debe ser 'M', 'F' u 'O'.");
    }
}
