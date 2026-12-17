namespace NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Ubigeo INEI (departamento / provincia / distrito). PK: código de 6 dígitos.
/// </summary>
public class Ubigeo
{
    public string Id           { get; private set; } = default!;  // CHAR(6)
    public string Departamento { get; private set; } = default!;
    public string Provincia    { get; private set; } = default!;
    public string Distrito     { get; private set; } = default!;

    private Ubigeo() { }
}
