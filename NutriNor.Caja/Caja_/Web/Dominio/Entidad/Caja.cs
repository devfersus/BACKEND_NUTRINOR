using NutriNor.Caja.Caja_.Web.Dominio.Excepciones;

namespace NutriNor.Caja.Caja_.Web.Dominio.Entidad;

/// <summary>
/// Entidad Caja. Mapea la tabla "caja" de PostgreSQL.
/// Gestiona el ciclo de vida: apertura, cierre y cambios de monto inicial.
/// </summary>
public class Caja
{
    public int       IdCaja                { get; private set; }
    public int       IdUsuario             { get; private set; }
    public int?      IdEmpleado            { get; private set; }
    public int       IdCuenta              { get; private set; }
    public int?      IdCajaAnterior        { get; private set; }
    public DateTime  FechaApertura         { get; private set; }
    public DateTime? FechaCierre           { get; private set; }
    public decimal   MontoAnterior         { get; private set; }
    public decimal   MontoInicial          { get; private set; }
    public decimal?  MontoSistema          { get; private set; }
    public decimal?  MontoContado          { get; private set; }
    public decimal?  Diferencia            { get; private set; }  // GENERATED ALWAYS AS
    public int?      IdMovimientoApertura  { get; private set; }
    public int?      IdMovimientoAjuste    { get; private set; }
    public string    Estado                { get; private set; } = "ABIERTA";
    public string?   Observacion           { get; private set; }

    // Navegación
    public ICollection<CajaCambioMonto> CambiosMonto { get; private set; } = [];

    private Caja() { }

    /// <summary>
    /// Abre una nueva caja. La BD asigna id y fecha_apertura.
    /// </summary>
    public static Caja Abrir(
        int     idUsuario,
        int?    idEmpleado,
        int     idCuenta,
        int?    idCajaAnterior,
        decimal montoAnterior,
        decimal montoInicial,
        string? observacion)
    {
        ValidarMontoInicial(montoInicial);

        return new Caja
        {
            IdUsuario            = idUsuario,
            IdEmpleado           = idEmpleado,
            IdCuenta             = idCuenta,
            IdCajaAnterior       = idCajaAnterior,
            FechaApertura        = DateTime.Now,
            MontoAnterior        = montoAnterior,
            MontoInicial         = montoInicial,
            Estado               = "ABIERTA",
            Observacion          = observacion?.Trim()
        };
    }

    /// <summary>
    /// Cierra la caja registrando el monto contado físicamente.
    /// </summary>
    public void Cerrar(decimal montoContado, decimal montoSistema, string? observacion = null)
    {
        if (Estado == "CERRADA")
            throw new CajaExcepcionDominio("La caja ya se encuentra cerrada.");

        if (montoContado < 0)
            throw new CajaExcepcionDominio("El monto contado no puede ser negativo.");

        MontoContado  = montoContado;
        MontoSistema  = montoSistema;
        FechaCierre   = DateTime.Now;
        Estado        = "CERRADA";

        if (observacion is not null)
            Observacion = observacion.Trim();
    }

    /// <summary>
    /// Cambia el monto inicial de la caja (solo mientras está abierta).
    /// Registra automáticamente el historial de cambio.
    /// </summary>
    public CajaCambioMonto CambiarMontoInicial(decimal nuevoMonto, int? idUsuario)
    {
        if (Estado == "CERRADA")
            throw new CajaExcepcionDominio("No se puede modificar el monto inicial de una caja cerrada.");

        ValidarMontoInicial(nuevoMonto);

        var cambio = CajaCambioMonto.Crear(IdCaja, MontoInicial, nuevoMonto, idUsuario);
        MontoInicial = nuevoMonto;
        CambiosMonto.Add(cambio);
        return cambio;
    }

    /// <summary>
    /// Registra el movimiento financiero de apertura.
    /// </summary>
    public void AsignarMovimientoApertura(int idMovimiento)
    {
        if (Estado == "CERRADA")
            throw new CajaExcepcionDominio("No se puede asignar movimiento de apertura a una caja cerrada.");

        IdMovimientoApertura = idMovimiento;
    }

    /// <summary>
    /// Registra el movimiento financiero de ajuste al cierre.
    /// </summary>
    public void AsignarMovimientoAjuste(int idMovimiento)
    {
        IdMovimientoAjuste = idMovimiento;
    }

    /// <summary>
    /// Elimina lógicamente la caja forzando el cierre sin monto contado (anulación).
    /// </summary>
    public void EliminarLogico()
    {
        if (Estado == "CERRADA")
            throw new CajaExcepcionDominio("La caja ya se encuentra cerrada y no puede ser anulada.");

        FechaCierre = DateTime.Now;
        Estado      = "CERRADA";
    }

    // ── Validaciones de dominio ──────────────────────────────────────────
    private static void ValidarMontoInicial(decimal monto)
    {
        if (monto < 0)
            throw new CajaExcepcionDominio("El monto inicial no puede ser negativo.");
    }
}
