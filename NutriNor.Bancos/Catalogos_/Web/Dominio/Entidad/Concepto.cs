namespace NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Concepto de movimiento financiero (ingreso/egreso/mixto).
/// </summary>
public class Concepto
{
    public int    Id              { get; private set; }
    public string Nombre          { get; private set; } = default!;
    public short  IdTipoConcepto  { get; private set; }
    public string Pide            { get; private set; } = "GLOSA"; // GLOSA | CLIENTE | PROVEEDOR | NINGUNO
    public bool   EsSistema       { get; private set; }
    public bool   Activo          { get; private set; }

    // Navegación
    public TipoConcepto? TipoConceptoNav { get; private set; }

    private Concepto() { }

    /// <summary>Crea un nuevo concepto de movimiento.</summary>
    public static Concepto Registrar(string nombre, short idTipoConcepto, string pide = "GLOSA", bool esSistema = false)
    {
        ValidarNombre(nombre);
        ValidarPide(pide);

        return new Concepto
        {
            Nombre         = nombre.Trim(),
            IdTipoConcepto = idTipoConcepto,
            Pide           = pide.ToUpper(),
            EsSistema      = esSistema,
            Activo         = true
        };
    }

    public void Actualizar(string nombre, short idTipoConcepto, string pide)
    {
        ValidarNombre(nombre);
        ValidarPide(pide);

        Nombre         = nombre.Trim();
        IdTipoConcepto = idTipoConcepto;
        Pide           = pide.ToUpper();
    }

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del concepto no puede estar vacío.");
        if (nombre.Length > 80)
            throw new ArgumentException("El nombre del concepto no puede superar los 80 caracteres.");
    }

    private static void ValidarPide(string pide)
    {
        if (pide is not ("GLOSA" or "CLIENTE" or "PROVEEDOR" or "NINGUNO"))
            throw new ArgumentException("El campo 'pide' debe ser GLOSA, CLIENTE, PROVEEDOR o NINGUNO.");
    }
}
