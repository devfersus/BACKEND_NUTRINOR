namespace NutriNor.Compras.Compra_.Web.Dominio.Entidad;

/// <summary>
/// Gasto adicional asociado a una compra. Mapea la tabla "gasto_compra".
/// </summary>
public class GastoCompra
{
    public int     Id         { get; private set; }
    public int     IdCompra   { get; private set; }
    public int     IdConcepto { get; private set; }
    public decimal Monto      { get; private set; }
    public string? Nota       { get; private set; }

    // Navegación
    public Compra? CompraNav { get; private set; }

    private GastoCompra() { }

    public static GastoCompra Crear(int idCompra, int idConcepto, decimal monto, string? nota)
    {
        if (monto < 0)
            throw new ArgumentException("El monto del gasto no puede ser negativo.", nameof(monto));
        return new GastoCompra
        {
            IdCompra   = idCompra,
            IdConcepto = idConcepto,
            Monto      = monto,
            Nota       = nota?.Trim()
        };
    }

    public void Actualizar(int idConcepto, decimal monto, string? nota)
    {
        if (monto < 0)
            throw new ArgumentException("El monto del gasto no puede ser negativo.", nameof(monto));
        IdConcepto = idConcepto;
        Monto      = monto;
        Nota       = nota?.Trim();
    }
}
