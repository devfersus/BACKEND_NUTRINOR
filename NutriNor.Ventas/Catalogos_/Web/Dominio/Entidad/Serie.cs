namespace NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Serie de comprobantes. Mapea la tabla "serie" de PostgreSQL.
/// </summary>
public class Serie
{
    public int    Id                  { get; private set; }
    public string SerieNombre         { get; private set; } = default!;
    public short  IdTipoComprobante   { get; private set; }
    public int    Correlativo         { get; private set; }
    public bool   Activo              { get; private set; } = true;

    // Navegación
    public TipoComprobante? TipoComprobanteNav { get; private set; }

    private Serie() { }

    public static Serie Registrar(string serie, short idTipoComprobante)
    {
        if (string.IsNullOrWhiteSpace(serie))
            throw new ArgumentException("La serie no puede estar vacía.");
        if (serie.Length > 4)
            throw new ArgumentException("La serie no puede superar 4 caracteres.");
        return new Serie
        {
            SerieNombre       = serie.Trim().ToUpperInvariant(),
            IdTipoComprobante = idTipoComprobante,
            Correlativo       = 0,
            Activo            = true
        };
    }

    public void Actualizar(string serie, short idTipoComprobante)
    {
        if (string.IsNullOrWhiteSpace(serie))
            throw new ArgumentException("La serie no puede estar vacía.");
        SerieNombre       = serie.Trim().ToUpperInvariant();
        IdTipoComprobante = idTipoComprobante;
    }

    public void IncrementarCorrelativo() => Correlativo++;

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;
}
