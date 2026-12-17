namespace NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Catálogo de tipos de concepto. Ids fijos: 1=Ingreso, 2=Egreso, 3=Mixto.
/// </summary>
public class TipoConcepto
{
    public short  Id     { get; private set; }
    public string Nombre { get; private set; } = default!;

    private TipoConcepto() { }
}
