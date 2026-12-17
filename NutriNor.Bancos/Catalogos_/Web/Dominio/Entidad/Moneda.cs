namespace NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Catálogo de monedas. Ids fijos: 1=Sol (PEN), 2=Dólar (USD).
/// </summary>
public class Moneda
{
    public int    Id        { get; private set; }
    public string Nombre    { get; private set; } = default!;
    public string Simbolo   { get; private set; } = default!;
    public string CodigoIso { get; private set; } = default!;
    public bool   Activo    { get; private set; }

    private Moneda() { }
}
