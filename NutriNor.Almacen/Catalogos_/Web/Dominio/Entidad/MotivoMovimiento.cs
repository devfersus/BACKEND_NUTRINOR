namespace NutriNor.Almacen.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Motivos de movimiento de inventario, agrupados por tipo de operación.
/// </summary>
public class MotivoMovimiento
{
    public int    Id               { get; private set; }
    public string Nombre           { get; private set; } = default!;
    public short  IdTipoOperacion  { get; private set; }
    public bool   Activo           { get; private set; } = true;

    // Navegación
    public TipoOperacion? TipoOperacionNav { get; private set; }

    private MotivoMovimiento() { }

    /// <summary>Crea un nuevo motivo de movimiento.</summary>
    public static MotivoMovimiento Registrar(string nombre, short idTipoOperacion)
    {
        ValidarNombre(nombre);
        return new MotivoMovimiento
        {
            Nombre          = nombre.Trim(),
            IdTipoOperacion = idTipoOperacion,
            Activo          = true
        };
    }

    public void Actualizar(string nombre, short idTipoOperacion)
    {
        ValidarNombre(nombre);
        Nombre          = nombre.Trim();
        IdTipoOperacion = idTipoOperacion;
    }

    public void Activar()   => Activo = true;
    public void Desactivar() => Activo = false;

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del motivo de movimiento no puede estar vacío.");
        if (nombre.Length > 80)
            throw new ArgumentException("El nombre no puede superar los 80 caracteres.");
    }
}
