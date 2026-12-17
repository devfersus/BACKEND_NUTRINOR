namespace NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Unidad de medida interna (tabla unidad_medida).
/// </summary>
public class UnidadMedida
{
    public int     Id              { get; private set; }
    public string  Nombre          { get; private set; } = default!;
    public string  Abreviatura     { get; private set; } = default!;
    public string? IdUnidadSunat   { get; private set; }
    public bool    Activo          { get; private set; } = true;

    // Navegación
    public UnidadSunat? UnidadSunatNav { get; private set; }

    private UnidadMedida() { }

    public static UnidadMedida Registrar(string nombre, string abreviatura, string? idUnidadSunat)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la unidad de medida no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(abreviatura))
            throw new ArgumentException("La abreviatura no puede estar vacía.");

        return new UnidadMedida
        {
            Nombre        = nombre.Trim(),
            Abreviatura   = abreviatura.Trim(),
            IdUnidadSunat = idUnidadSunat?.Trim().ToUpperInvariant(),
            Activo        = true
        };
    }

    public void Actualizar(string nombre, string abreviatura, string? idUnidadSunat)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la unidad de medida no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(abreviatura))
            throw new ArgumentException("La abreviatura no puede estar vacía.");

        Nombre        = nombre.Trim();
        Abreviatura   = abreviatura.Trim();
        IdUnidadSunat = idUnidadSunat?.Trim().ToUpperInvariant();
    }

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;
}
