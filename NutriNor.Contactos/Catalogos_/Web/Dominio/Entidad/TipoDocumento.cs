namespace NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Catálogo SUNAT N° 06. Ids fijos: 1=DNI, 2=RUC, 3=Pasaporte, etc.
/// </summary>
public class TipoDocumento
{
    public short  Id           { get; private set; }
    public string Nombre       { get; private set; } = default!;
    public string CodigoSunat  { get; private set; } = default!;
    public short? Longitud     { get; private set; }
    public bool   Activo       { get; private set; }

    private TipoDocumento() { }
}
