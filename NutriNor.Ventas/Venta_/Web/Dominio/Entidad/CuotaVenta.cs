using NutriNor.Ventas.Venta_.Web.Dominio.Excepciones;

namespace NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

/// <summary>
/// Cuota de pago de una venta a crédito. Mapea la tabla "cuota_venta".
/// </summary>
public class CuotaVenta
{
    public int      Id           { get; private set; }
    public int      IdVenta      { get; private set; }
    public short    Numero       { get; private set; }
    public decimal  Monto        { get; private set; }
    public DateOnly FechaLimite  { get; private set; }
    public bool     Pagado       { get; private set; }

    // Navegación
    public Venta? VentaNav { get; private set; }

    private CuotaVenta() { }

    public static CuotaVenta Crear(int idVenta, short numero, decimal monto, DateOnly fechaLimite)
    {
        if (monto <= 0)
            throw new VentaExcepcionDominio("El monto de la cuota debe ser mayor a cero.");
        return new CuotaVenta
        {
            IdVenta     = idVenta,
            Numero      = numero,
            Monto       = monto,
            FechaLimite = fechaLimite,
            Pagado      = false
        };
    }

    public void MarcarPagada()   => Pagado = true;
    public void MarcarPendiente() => Pagado = false;
}
