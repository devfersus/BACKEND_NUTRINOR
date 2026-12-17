namespace NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Variante de producto (tabla variante). Ej: Color, Talla.
/// </summary>
public class Variante
{
    public int    Id     { get; private set; }
    public string Nombre { get; private set; } = default!;
    public bool   Activo { get; private set; } = true;

    // Navegación
    public ICollection<VarianteValor> Valores { get; private set; } = [];

    private Variante() { }

    public static Variante Registrar(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la variante no puede estar vacío.");
        if (nombre.Length > 40)
            throw new ArgumentException("El nombre no puede superar los 40 caracteres.");

        return new Variante { Nombre = nombre.Trim(), Activo = true };
    }

    public void Actualizar(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la variante no puede estar vacío.");
        if (nombre.Length > 40)
            throw new ArgumentException("El nombre no puede superar los 40 caracteres.");

        Nombre = nombre.Trim();
    }

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;
}
