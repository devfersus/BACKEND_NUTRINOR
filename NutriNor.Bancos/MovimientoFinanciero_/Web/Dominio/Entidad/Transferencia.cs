using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Excepciones;

namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Entidad;

/// <summary>
/// Transferencia de fondos entre cuentas financieras.
/// </summary>
public class Transferencia
{
    public int      Id               { get; private set; }
    public int?     IdCuentaOrigen   { get; private set; }
    public int      IdCuentaDestino  { get; private set; }
    public decimal  MontoSalida      { get; private set; }
    public decimal  MontoLlegada     { get; private set; }
    public DateOnly Fecha            { get; private set; }
    public string?  Glosa            { get; private set; }
    public int?     IdCaja           { get; private set; }
    public int?     IdUsuario        { get; private set; }

    private Transferencia() { }

    /// <summary>Registra una nueva transferencia entre cuentas.</summary>
    public static Transferencia Registrar(
        int?    idCuentaOrigen,
        int     idCuentaDestino,
        decimal montoSalida,
        decimal montoLlegada,
        DateOnly fecha,
        string? glosa     = null,
        int?    idCaja    = null,
        int?    idUsuario = null)
    {
        ValidarMonto(montoSalida,  nameof(montoSalida));
        ValidarMonto(montoLlegada, nameof(montoLlegada));

        return new Transferencia
        {
            IdCuentaOrigen  = idCuentaOrigen,
            IdCuentaDestino = idCuentaDestino,
            MontoSalida     = montoSalida,
            MontoLlegada    = montoLlegada,
            Fecha           = fecha,
            Glosa           = glosa?.Trim(),
            IdCaja          = idCaja,
            IdUsuario       = idUsuario
        };
    }

    private static void ValidarMonto(decimal monto, string campo)
    {
        if (monto <= 0)
            throw new TransferenciaExcepcionDominio($"El campo {campo} debe ser mayor a cero.");
    }
}
