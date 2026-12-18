using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace NutriNor.Compartido.Importacion;

/// <summary>
/// Interpreta los textos de las celdas. Lo que no se entiende se agrega a los errores de la fila.
/// `campo` va con su artículo ("el precio de venta") para armar los mensajes.
/// </summary>
public static class LectorCeldas
{
    private const decimal MaximoValor = 99_999_999m;   // numeric(12,4)

    public const int MaximoFilas = 2000;

    public static void ValidarCantidadFilas<TFila>(ImportarDTO<TFila> r) where TFila : IFilaImportada
    {
        if (r.Filas is null || r.Filas.Count == 0)
            throw new ArgumentException("El archivo no tiene datos.");
        if (r.Filas.Count > MaximoFilas)
            throw new ArgumentException($"El archivo tiene {r.Filas.Count} filas; el máximo por carga es {MaximoFilas}.");
    }

    public static string? Limpiar(string? t)
    {
        var limpio = Regex.Replace(t ?? "", @"\s+", " ").Trim();
        return limpio.Length == 0 ? null : limpio;
    }

    /// <summary>Para comparar nombres sin distinguir mayúsculas ni tildes.</summary>
    public static string SinTildes(string t) =>
        string.Concat(t.Trim().ToUpperInvariant().Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));

    public static bool Igual(string? a, string? b) => a is not null && b is not null && SinTildes(a) == SinTildes(b);

    private static string Mayuscula(string t) => char.ToUpper(t[0]) + t[1..];

    public static string? Texto(string? celda, string campo, int maximo, bool obligatorio, List<string> errores)
    {
        var t = Limpiar(celda);
        if (t is null && obligatorio) errores.Add($"Falta {campo}");
        if (t?.Length > maximo) errores.Add($"{Mayuscula(campo)} supera los {maximo} caracteres");
        return t;
    }

    /// <summary>Acepta 1234.5, 1,234.50, 12,50, S/ 12.50 y 15%. Vacío = 0 si no es obligatorio.</summary>
    public static decimal Numero(string? celda, string campo, bool obligatorio, List<string> errores)
    {
        var t = Regex.Replace(celda ?? "", @"^\s*S/\.?|\s|%\s*$", "", RegexOptions.IgnoreCase);
        if (t.Length == 0)
        {
            if (obligatorio) errores.Add($"Falta {campo}");
            return 0;
        }
        if (Regex.IsMatch(t, @"^-?\d{1,3}(,\d{3})+(\.\d+)?$")) t = t.Replace(",", "");        // 1,234.50
        else if (Regex.IsMatch(t, @"^-?\d+,\d{1,2}$")) t = t.Replace(',', '.');                // 12,50

        if (!decimal.TryParse(t, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent,
                CultureInfo.InvariantCulture, out var valor))
            errores.Add($"{Mayuscula(campo)} no es un número: {celda!.Trim()}");
        else if (valor < 0) errores.Add($"{Mayuscula(campo)} no puede ser menor a cero");
        else if (valor > MaximoValor) errores.Add($"{Mayuscula(campo)} es demasiado grande");
        return Math.Round(valor, 4);
    }

    public static decimal NumeroPositivo(string? celda, string campo, List<string> errores)
    {
        var antes = errores.Count;
        var valor = Numero(celda, campo, true, errores);
        if (errores.Count == antes && valor <= 0) errores.Add($"{Mayuscula(campo)} debe ser mayor a cero");
        return valor;
    }

    /// <summary>Vacío = sin límite.</summary>
    public static int? LimiteUso(string? celda, List<string> errores)
    {
        var t = Limpiar(celda);
        if (t is null) return null;
        if (int.TryParse(t, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n > 0) return n;
        errores.Add($"El límite de uso debe ser un número entero mayor a cero: {t}");
        return null;
    }

    /// <summary>Excel guarda las fechas como días desde el 30/12/1899; como texto se acepta día/mes/año.</summary>
    public static DateOnly Fecha(string? celda, string campo, List<string> errores)
    {
        var t = Limpiar(celda);
        if (t is null) { errores.Add($"Falta {campo}"); return default; }

        if (double.TryParse(t, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var dias) && dias is >= 36526 and < 73051)
            return DateOnly.FromDateTime(DateTime.FromOADate(dias));   // del 2000 al 2099
        if (DateOnly.TryParseExact(t, ["d/M/yyyy", "d-M-yyyy", "d.M.yyyy", "yyyy-M-d", "d/M/yy"],
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha) && fecha.Year is >= 2000 and < 2100)
            return fecha;
        errores.Add($"{Mayuscula(campo)} no es válida: {t}. Use día/mes/año");
        return default;
    }

    /// <summary>Devuelve el valor de la opción que escribió el usuario. El primer nombre es el que se sugiere.</summary>
    public static T? Opcion<T>(string? celda, string campo, List<string> errores, params (T Valor, string[] Nombres)[] opciones)
        where T : struct
    {
        var t = Limpiar(celda);
        foreach (var o in opciones)
            if (o.Nombres.Any(n => Igual(n, t))) return o.Valor;

        var validas = string.Join(" o ", opciones.Select(o => o.Nombres[0]));
        errores.Add(t is null ? $"Falta {campo}: escriba {validas}" : $"{Mayuscula(campo)} no se reconoce ({t}): escriba {validas}");
        return null;
    }
}
