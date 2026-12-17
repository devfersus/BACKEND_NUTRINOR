namespace NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Catálogo de tipos de cuenta. Ids fijos: 1=Corriente, 2=Ahorro, 3=Efectivo, 4=Ajuste.
/// </summary>
public class TipoCuenta
{
    public short  Id     { get; private set; }
    public string Nombre { get; private set; } = default!;

    private TipoCuenta() { }
}
