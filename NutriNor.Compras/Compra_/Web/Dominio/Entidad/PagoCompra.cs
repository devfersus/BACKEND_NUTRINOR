namespace NutriNor.Compras.Compra_.Web.Dominio.Entidad;

/// <summary>
/// Registro de pago aplicado a una compra. Mapea la tabla "pago_compra".
/// </summary>
public class PagoCompra
{
    public int     Id                    { get; private set; }
    public int     IdMovimientoFinanciero { get; private set; }
    public int     IdCompra              { get; private set; }
    public decimal Monto                 { get; private set; }

    // Navegación
    public Compra? CompraNav { get; private set; }

    private PagoCompra() { }

    public static PagoCompra Crear(int idMovimientoFinanciero, int idCompra, decimal monto)
    {
        if (monto <= 0)
            throw new ArgumentException("El monto del pago debe ser mayor a cero.", nameof(monto));
        return new PagoCompra
        {
            IdMovimientoFinanciero = idMovimientoFinanciero,
            IdCompra               = idCompra,
            Monto                  = monto
        };
    }
}
