namespace NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Configuración global del módulo de abastecimiento (singleton, id=1).
/// Mapea la tabla "configuracion_abastecimiento".
/// </summary>
public class ConfiguracionAbastecimiento
{
    public short  Id              { get; private set; } = 1;
    public string Periodo         { get; private set; } = "MENSUAL";
    public short  DiasDisponibles { get; private set; } = 24;

    private ConfiguracionAbastecimiento() { }

    public static ConfiguracionAbastecimiento Registrar(string periodo, short diasDisponibles)
    {
        ValidarPeriodo(periodo);
        ValidarDias(diasDisponibles);
        return new ConfiguracionAbastecimiento
        {
            Id              = 1,
            Periodo         = periodo,
            DiasDisponibles = diasDisponibles
        };
    }

    public void Actualizar(string periodo, short diasDisponibles)
    {
        ValidarPeriodo(periodo);
        ValidarDias(diasDisponibles);
        Periodo         = periodo;
        DiasDisponibles = diasDisponibles;
    }

    private static void ValidarPeriodo(string periodo)
    {
        string[] validos = ["SEMANAL", "QUINCENAL", "MENSUAL", "TRIMESTRAL"];
        if (!validos.Contains(periodo))
            throw new ArgumentException($"Periodo inválido. Valores permitidos: {string.Join(", ", validos)}.", nameof(periodo));
    }

    private static void ValidarDias(short dias)
    {
        if (dias <= 0)
            throw new ArgumentException("Los días disponibles deben ser mayores a cero.", nameof(dias));
    }
}
