namespace NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Categoría (y subcategoría) de cliente. Árbol padre/hijo de un nivel.
/// </summary>
public class CategoriaCliente
{
    public int    Id          { get; private set; }
    public string Nombre      { get; private set; } = default!;
    public int?   IdPadre     { get; private set; }
    public bool   Activo      { get; private set; }

    public CategoriaCliente? Padre      { get; private set; }
    public ICollection<CategoriaCliente> Hijos { get; private set; } = [];

    private CategoriaCliente() { }

    public static CategoriaCliente Registrar(string nombre, int? idPadre = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la categoría no puede estar vacío.");
        return new CategoriaCliente { Nombre = nombre.Trim(), IdPadre = idPadre, Activo = true };
    }

    public void Actualizar(string nombre, int? idPadre = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la categoría no puede estar vacío.");
        Nombre  = nombre.Trim();
        IdPadre = idPadre;
    }

    public void Desactivar() => Activo = false;
    public void Activar()    => Activo = true;
}
