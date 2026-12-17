using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Excepciones;

namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Entidad;

/// <summary>
/// Conciliación bancaria entre saldo del banco y saldo del sistema.
/// La columna "diferencia" es GENERATED ALWAYS AS en PostgreSQL.
/// </summary>
public class Conciliacion
{
    public int      Id             { get; private set; }
    public int      IdCuenta       { get; private set; }
    public DateOnly FechaInicio    { get; private set; }
    public DateOnly FechaFin       { get; private set; }
    public decimal  SaldoBanco     { get; private set; }
    public decimal  SaldoSistema   { get; private set; }
    /// <summary>Calculada por PostgreSQL: saldo_banco - saldo_sistema. No escribir.</summary>
    public decimal  Diferencia     { get; private set; }
    public string   Estado         { get; private set; } = "BORRADOR"; // BORRADOR | CERRADA
    public DateTime FechaRegistro  { get; private set; }
    public int?     IdUsuario      { get; private set; }

    private Conciliacion() { }

    /// <summary>Crea una nueva conciliación en estado BORRADOR.</summary>
    public static Conciliacion Registrar(
        int     idCuenta,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        decimal saldoBanco,
        decimal saldoSistema,
        int?    idUsuario = null)
    {
        if (fechaFin < fechaInicio)
            throw new ConciliacionExcepcionDominio("La fecha fin no puede ser anterior a la fecha inicio.");

        return new Conciliacion
        {
            IdCuenta     = idCuenta,
            FechaInicio  = fechaInicio,
            FechaFin     = fechaFin,
            SaldoBanco   = saldoBanco,
            SaldoSistema = saldoSistema,
            Estado       = "BORRADOR",
            FechaRegistro = DateTime.Now,
            IdUsuario    = idUsuario
        };
    }

    public void ActualizarSaldos(decimal saldoBanco, decimal saldoSistema)
    {
        if (Estado == "CERRADA")
            throw new ConciliacionExcepcionDominio("No se puede modificar una conciliación cerrada.");
        SaldoBanco   = saldoBanco;
        SaldoSistema = saldoSistema;
    }

    public void Cerrar()
    {
        if (Estado == "CERRADA")
            throw new ConciliacionExcepcionDominio("La conciliación ya se encuentra cerrada.");
        Estado = "CERRADA";
    }

    public void Reabrir() => Estado = "BORRADOR";
}
