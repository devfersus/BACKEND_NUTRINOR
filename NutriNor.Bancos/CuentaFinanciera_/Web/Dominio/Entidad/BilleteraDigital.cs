using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Excepciones;

namespace NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Entidad;

/// <summary>
/// Billetera digital (Yape, Plin, etc.) asociada a una cuenta financiera.
/// </summary>
public class BilleteraDigital
{
    public int     Id                  { get; private set; }
    public int     IdCuenta            { get; private set; }
    public string  NumeroCelular       { get; private set; } = default!;
    public string? Titular             { get; private set; }

    // Navegación
    public CuentaFinanciera? CuentaNav { get; private set; }

    private BilleteraDigital() { }

    /// <summary>Crea una billetera digital asociada a una cuenta existente.</summary>
    public static BilleteraDigital Registrar(int idCuenta, string numeroCelular, string? titular = null)
    {
        ValidarCelular(numeroCelular);

        return new BilleteraDigital
        {
            IdCuenta      = idCuenta,
            NumeroCelular = numeroCelular.Trim(),
            Titular       = titular?.Trim()
        };
    }

    public void Actualizar(string numeroCelular, string? titular)
    {
        ValidarCelular(numeroCelular);
        NumeroCelular = numeroCelular.Trim();
        Titular       = titular?.Trim();
    }

    private static void ValidarCelular(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new CuentaFinancieraExcepcionDominio("El número de celular de la billetera no puede estar vacío.");
        if (numero.Length > 15)
            throw new CuentaFinancieraExcepcionDominio("El número de celular no puede superar los 15 caracteres.");
    }
}
