namespace NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Catálogo de tipos de documento de compra. Mapea la tabla "tipo_documento_compra".
/// </summary>
public class TipoDocumentoCompra
{
    public short   Id           { get; private set; }
    public string  Nombre       { get; private set; } = default!;
    public string? CodigoSunat  { get; private set; }
    public bool    Activo       { get; private set; } = true;

    private TipoDocumentoCompra() { }

    public static TipoDocumentoCompra Registrar(short id, string nombre, string? codigoSunat, bool activo = true)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del tipo de documento no puede estar vacío.", nameof(nombre));
        if (nombre.Length > 40)
            throw new ArgumentException("El nombre no puede superar los 40 caracteres.", nameof(nombre));

        return new TipoDocumentoCompra
        {
            Id          = id,
            Nombre      = nombre.Trim(),
            CodigoSunat = codigoSunat?.Trim(),
            Activo      = activo
        };
    }

    public void Actualizar(string nombre, string? codigoSunat, bool activo)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del tipo de documento no puede estar vacío.", nameof(nombre));
        if (nombre.Length > 40)
            throw new ArgumentException("El nombre no puede superar los 40 caracteres.", nameof(nombre));

        Nombre      = nombre.Trim();
        CodigoSunat = codigoSunat?.Trim();
        Activo      = activo;
    }
}
