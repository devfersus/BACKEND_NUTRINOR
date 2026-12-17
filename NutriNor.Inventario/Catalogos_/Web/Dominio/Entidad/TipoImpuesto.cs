namespace NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Tipo de impuesto (tabla tipo_impuesto). PK = SMALLINT.
/// Catálogo estático; los valores los inserta el script SQL inicial.
/// </summary>
public class TipoImpuesto
{
    public short   Id          { get; private set; }
    public string  Nombre      { get; private set; } = default!;
    public decimal Porcentaje  { get; private set; }

    private TipoImpuesto() { }

    public static TipoImpuesto Registrar(short id, string nombre, decimal porcentaje)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del tipo de impuesto no puede estar vacío.");
        if (porcentaje < 0)
            throw new ArgumentException("El porcentaje no puede ser negativo.");

        return new TipoImpuesto { Id = id, Nombre = nombre.Trim(), Porcentaje = porcentaje };
    }
}
