namespace NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Unidad de medida SUNAT (tabla unidad_sunat). PK = CHAR(3).
/// Catálogo de solo lectura; no se modifica desde la aplicación.
/// </summary>
public class UnidadSunat
{
    public string Id          { get; private set; } = default!;
    public string Descripcion { get; private set; } = default!;

    private UnidadSunat() { }

    public static UnidadSunat Registrar(string id, string descripcion)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Length > 3)
            throw new ArgumentException("El código SUNAT debe tener entre 1 y 3 caracteres.");
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException("La descripción no puede estar vacía.");

        return new UnidadSunat
        {
            Id          = id.Trim().ToUpperInvariant(),
            Descripcion = descripcion.Trim()
        };
    }
}
