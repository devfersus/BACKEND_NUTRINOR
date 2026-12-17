using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Excepciones;

namespace NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Entidad;

/// <summary>
/// Cuenta financiera (banco, caja, billetera). Mapea la tabla "cuenta_financiera".
/// </summary>
public class CuentaFinanciera
{
    public int      Id            { get; private set; }
    public string   Nombre        { get; private set; } = default!;
    public short    IdTipoCuenta  { get; private set; }
    public int      IdMoneda      { get; private set; }
    public string?  NumeroCuenta  { get; private set; }
    public decimal  SaldoInicial  { get; private set; }
    public decimal  SaldoActual   { get; private set; }
    public bool     Activo        { get; private set; }

    // Navegación
    public BilleteraDigital? BilleteraDigitalNav { get; private set; }

    private CuentaFinanciera() { }

    /// <summary>Crea una nueva cuenta financiera.</summary>
    public static CuentaFinanciera Registrar(
        string  nombre,
        short   idTipoCuenta,
        int     idMoneda       = 1,
        string? numeroCuenta   = null,
        decimal saldoInicial   = 0m)
    {
        ValidarNombre(nombre);

        return new CuentaFinanciera
        {
            Nombre       = nombre.Trim(),
            IdTipoCuenta = idTipoCuenta,
            IdMoneda     = idMoneda,
            NumeroCuenta = numeroCuenta?.Trim(),
            SaldoInicial = saldoInicial,
            SaldoActual  = saldoInicial,
            Activo       = true
        };
    }

    public void Actualizar(string nombre, short idTipoCuenta, int idMoneda, string? numeroCuenta)
    {
        ValidarNombre(nombre);
        Nombre       = nombre.Trim();
        IdTipoCuenta = idTipoCuenta;
        IdMoneda     = idMoneda;
        NumeroCuenta = numeroCuenta?.Trim();
    }

    public void AjustarSaldo(decimal nuevoSaldo) => SaldoActual = nuevoSaldo;

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new CuentaFinancieraExcepcionDominio("El nombre de la cuenta no puede estar vacío.");
        if (nombre.Length > 80)
            throw new CuentaFinancieraExcepcionDominio("El nombre de la cuenta no puede superar los 80 caracteres.");
    }
}
