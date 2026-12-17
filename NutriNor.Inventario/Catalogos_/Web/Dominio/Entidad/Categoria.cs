namespace NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Categoría de producto (tabla categoria).
/// </summary>
public class Categoria
{
    public int    Id          { get; private set; }
    public string Descripcion { get; private set; } = default!;
    public bool   Activo      { get; private set; } = true;

    private Categoria() { }

    public static Categoria Registrar(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException("La descripción de la categoría no puede estar vacía.");
        if (descripcion.Length > 80)
            throw new ArgumentException("La descripción no puede superar los 80 caracteres.");

        return new Categoria { Descripcion = descripcion.Trim(), Activo = true };
    }

    public void Actualizar(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException("La descripción de la categoría no puede estar vacía.");
        if (descripcion.Length > 80)
            throw new ArgumentException("La descripción no puede superar los 80 caracteres.");

        Descripcion = descripcion.Trim();
    }

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;
}
