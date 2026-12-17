using System.Text.RegularExpressions;

namespace NutriNor.Compartido.Comun;

/// <summary>Validaciones comunes de datos de contacto. Lanzan ArgumentException (responde 400).</summary>
public static partial class ValidadorDatos
{
    public const short TipoDni = 1;
    public const short TipoRuc = 2;

    /// <summary>DNI = 8 dígitos; RUC = 11 dígitos que empiezan con 10, 15, 17 o 20; otros: 4 a 15 caracteres alfanuméricos.</summary>
    public static void ValidarDocumento(short? idTipoDocumento, string? numero)
    {
        if (string.IsNullOrWhiteSpace(numero)) return;
        var n = numero.Trim();
        switch (idTipoDocumento)
        {
            case TipoDni when !SoloDigitos().IsMatch(n) || n.Length != 8:
                throw new ArgumentException("El DNI debe tener 8 dígitos.");
            case TipoRuc when !SoloDigitos().IsMatch(n) || n.Length != 11:
                throw new ArgumentException("El RUC debe tener 11 dígitos.");
            case TipoRuc when !(n.StartsWith("10") || n.StartsWith("15") || n.StartsWith("17") || n.StartsWith("20")):
                throw new ArgumentException("El RUC debe empezar con 10, 15, 17 o 20.");
            case not (TipoDni or TipoRuc) when !Alfanumerico().IsMatch(n):
                throw new ArgumentException("El número de documento debe tener entre 4 y 15 letras o números.");
        }
    }

    public static void ValidarCorreo(string? correo)
    {
        if (string.IsNullOrWhiteSpace(correo)) return;
        if (!Correo().IsMatch(correo.Trim()))
            throw new ArgumentException($"El correo «{correo.Trim()}» no es válido.");
    }

    public static void ValidarFechaNacimiento(DateOnly? fecha)
    {
        if (fecha is null) return;
        var hoy = DateOnly.FromDateTime(DateTime.Now);
        if (fecha > hoy)
            throw new ArgumentException("La fecha de nacimiento no puede ser futura.");
        if (fecha < hoy.AddYears(-120))
            throw new ArgumentException("La fecha de nacimiento no es válida.");
    }

    [GeneratedRegex(@"^\d+$")]
    private static partial Regex SoloDigitos();

    [GeneratedRegex(@"^[A-Za-z0-9-]{4,15}$")]
    private static partial Regex Alfanumerico();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$")]
    private static partial Regex Correo();
}
