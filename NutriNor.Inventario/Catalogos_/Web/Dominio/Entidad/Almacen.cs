namespace NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Almacén físico o virtual (tabla almacen).
/// </summary>
public class Almacen
{
    public int     Id        { get; private set; }
    public string  Nombre    { get; private set; } = default!;
    public string? Ubicacion { get; private set; }
    public bool    Activo    { get; private set; } = true;

    private Almacen() { }

    public static Almacen Registrar(string nombre, string? ubicacion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del almacén no puede estar vacío.");
        if (nombre.Length > 80)
            throw new ArgumentException("El nombre no puede superar los 80 caracteres.");

        return new Almacen
        {
            Nombre    = nombre.Trim(),
            Ubicacion = ubicacion?.Trim(),
            Activo    = true
        };
    }

    public void Actualizar(string nombre, string? ubicacion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del almacén no puede estar vacío.");
        if (nombre.Length > 80)
            throw new ArgumentException("El nombre no puede superar los 80 caracteres.");

        Nombre    = nombre.Trim();
        Ubicacion = ubicacion?.Trim();
    }

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;
}
