namespace NutriNor.Caja.Caja_.Web.Dominio.Entidad;

/// <summary>
/// Historial de cambios al monto inicial de una caja.
/// Mapea la tabla "caja_cambio_monto" de PostgreSQL.
/// </summary>
public class CajaCambioMonto
{
    public int      IdCajaCambioMonto { get; private set; }
    public int      IdCaja            { get; private set; }
    public decimal  MontoOriginal     { get; private set; }
    public decimal  NuevoMonto        { get; private set; }
    public int?     IdUsuario         { get; private set; }
    public DateTime Fecha             { get; private set; }

    // Navegación
    public Caja? CajaNav { get; private set; }

    private CajaCambioMonto() { }

    /// <summary>
    /// Crea un registro de cambio de monto inicial.
    /// </summary>
    public static CajaCambioMonto Crear(int idCaja, decimal montoOriginal, decimal nuevoMonto, int? idUsuario)
    {
        if (nuevoMonto < 0)
            throw new ArgumentException("El nuevo monto no puede ser negativo.", nameof(nuevoMonto));

        return new CajaCambioMonto
        {
            IdCaja        = idCaja,
            MontoOriginal = montoOriginal,
            NuevoMonto    = nuevoMonto,
            IdUsuario     = idUsuario,
            Fecha         = DateTime.Now
        };
    }
}
