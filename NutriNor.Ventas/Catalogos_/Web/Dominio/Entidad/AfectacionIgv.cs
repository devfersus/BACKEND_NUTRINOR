namespace NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Tipos de afectación del IGV (Gravado, Exonerado, Inafecto, Gratuito).
/// Mapea la tabla "afectacion_igv" de PostgreSQL.
/// </summary>
public class AfectacionIgv
{
    public short   Id               { get; private set; }
    public string  Nombre           { get; private set; } = default!;
    public short   IdTipoImpuesto   { get; private set; }  // FK cross-módulo
    public bool    EsGratuito       { get; private set; }
    public string? CodigoSunat      { get; private set; }

    private AfectacionIgv() { }

    public static AfectacionIgv Registrar(string nombre, short idTipoImpuesto, bool esGratuito, string? codigoSunat)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la afectación IGV no puede estar vacío.");
        return new AfectacionIgv
        {
            Nombre         = nombre.Trim(),
            IdTipoImpuesto = idTipoImpuesto,
            EsGratuito     = esGratuito,
            CodigoSunat    = codigoSunat?.Trim()
        };
    }

    public void Actualizar(string nombre, short idTipoImpuesto, bool esGratuito, string? codigoSunat)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la afectación IGV no puede estar vacío.");
        Nombre         = nombre.Trim();
        IdTipoImpuesto = idTipoImpuesto;
        EsGratuito     = esGratuito;
        CodigoSunat    = codigoSunat?.Trim();
    }
}
