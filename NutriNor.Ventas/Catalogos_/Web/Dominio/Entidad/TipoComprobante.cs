namespace NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Catálogo de tipos de comprobante (Ticket, Boleta, Factura, Nota de Crédito, Nota de Débito).
/// Mapea la tabla "tipo_comprobante" de PostgreSQL.
/// </summary>
public class TipoComprobante
{
    public short   Id               { get; private set; }
    public string  Nombre           { get; private set; } = default!;
    public string? CodigoSunat      { get; private set; }
    public bool    EsElectronico    { get; private set; }
    public bool    Activo           { get; private set; } = true;

    private TipoComprobante() { }

    public static TipoComprobante Registrar(string nombre, string? codigoSunat, bool esElectronico)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del tipo de comprobante no puede estar vacío.");
        return new TipoComprobante
        {
            Nombre        = nombre.Trim(),
            CodigoSunat   = codigoSunat?.Trim(),
            EsElectronico = esElectronico,
            Activo        = true
        };
    }

    public void Actualizar(string nombre, string? codigoSunat, bool esElectronico)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del tipo de comprobante no puede estar vacío.");
        Nombre        = nombre.Trim();
        CodigoSunat   = codigoSunat?.Trim();
        EsElectronico = esElectronico;
    }

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;
}
