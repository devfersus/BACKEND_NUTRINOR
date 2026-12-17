namespace NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Entidad financiera (banco, caja, etc.). Mapea la tabla "entidad_financiera".
/// </summary>
public class EntidadFinanciera
{
    public int     Id     { get; private set; }
    public string  Nombre { get; private set; } = default!;
    public string? Ruc    { get; private set; }
    public bool    Activo { get; private set; } = true;

    private EntidadFinanciera() { }

    public static EntidadFinanciera Registrar(string nombre, string? ruc, bool activo = true)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la entidad financiera no puede estar vacío.", nameof(nombre));
        if (nombre.Length > 120)
            throw new ArgumentException("El nombre no puede superar los 120 caracteres.", nameof(nombre));

        return new EntidadFinanciera
        {
            Nombre = nombre.Trim(),
            Ruc    = ruc?.Trim(),
            Activo = activo
        };
    }

    public void Actualizar(string nombre, string? ruc, bool activo)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la entidad financiera no puede estar vacío.", nameof(nombre));
        if (nombre.Length > 120)
            throw new ArgumentException("El nombre no puede superar los 120 caracteres.", nameof(nombre));

        Nombre = nombre.Trim();
        Ruc    = ruc?.Trim();
        Activo = activo;
    }
}
