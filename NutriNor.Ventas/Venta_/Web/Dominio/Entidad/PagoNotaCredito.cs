using NutriNor.Ventas.Venta_.Web.Dominio.Excepciones;

namespace NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

/// <summary>
/// Aplicación de una nota de crédito a una venta. Mapea "pago_nota_credito".
/// </summary>
public class PagoNotaCredito
{
    public int      Id              { get; private set; }
    public int      IdVenta         { get; private set; }
    public int      IdNotaCredito   { get; private set; }
    public decimal  Monto           { get; private set; }
    public DateOnly Fecha           { get; private set; }

    private PagoNotaCredito() { }

    public static PagoNotaCredito Registrar(int idVenta, int idNotaCredito, decimal monto, DateOnly fecha)
    {
        if (monto <= 0)
            throw new VentaExcepcionDominio("El monto del pago con nota de crédito debe ser mayor a cero.");
        if (idVenta == idNotaCredito)
            throw new VentaExcepcionDominio("La venta y la nota de crédito no pueden ser la misma.");
        return new PagoNotaCredito
        {
            IdVenta       = idVenta,
            IdNotaCredito = idNotaCredito,
            Monto         = monto,
            Fecha         = fecha
        };
    }
}
