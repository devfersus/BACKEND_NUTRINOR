namespace NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Tasa ICBPER por año. Mapea la tabla "tasa_icbper" de PostgreSQL.
/// </summary>
public class TasaIcbper
{
    public short   Anio  { get; private set; }
    public decimal Monto { get; private set; }

    private TasaIcbper() { }

    public static TasaIcbper Registrar(short anio, decimal monto)
    {
        if (monto < 0)
            throw new ArgumentException("El monto de la tasa ICBPER no puede ser negativo.");
        return new TasaIcbper { Anio = anio, Monto = monto };
    }

    public void ActualizarMonto(decimal monto)
    {
        if (monto < 0)
            throw new ArgumentException("El monto de la tasa ICBPER no puede ser negativo.");
        Monto = monto;
    }
}
