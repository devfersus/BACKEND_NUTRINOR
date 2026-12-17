using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Contactos.Proveedor_.Web.Dominio.Excepciones;

namespace NutriNor.Contactos.Proveedor_.Web.Dominio.Entidad;

/// <summary>Entidad Proveedor. Mapea la tabla "proveedor" de PostgreSQL.</summary>
public class Proveedor
{
    public int     Id                     { get; private set; }
    public string  RazonSocial            { get; private set; } = default!;
    public short   IdTipoDocumento        { get; private set; }
    public string? NumeroDocumento        { get; private set; }
    public string? Direccion              { get; private set; }
    public string? Telefono               { get; private set; }
    public string? Correo                 { get; private set; }
    public int?    IdCategoriaProveedor   { get; private set; }
    public int?    IdEmpleado             { get; private set; }
    public bool    Activo                 { get; private set; } = true;
    public DateTime  FechaRegistro        { get; private set; }
    public DateTime? FechaEliminacion     { get; private set; }

    // Navegación
    public TipoDocumento?        TipoDocumentoNav       { get; private set; }
    public CategoriaProveedor?   CategoriaProveedorNav  { get; private set; }

    private Proveedor() { }

    public static Proveedor Registrar(
        string  razonSocial,
        short   idTipoDocumento,
        string? numeroDocumento,
        string? direccion,
        string? telefono,
        string? correo,
        int?    idCategoriaProveedor,
        int?    idEmpleado)
    {
        ValidarRazonSocial(razonSocial);

        return new Proveedor
        {
            RazonSocial          = razonSocial.Trim(),
            IdTipoDocumento      = idTipoDocumento,
            NumeroDocumento      = numeroDocumento?.Trim(),
            Direccion            = direccion?.Trim(),
            Telefono             = telefono?.Trim(),
            Correo               = correo?.Trim().ToLowerInvariant(),
            IdCategoriaProveedor = idCategoriaProveedor,
            IdEmpleado           = idEmpleado,
            Activo               = true,
            FechaRegistro        = DateTime.Now
        };
    }

    public void Actualizar(
        string  razonSocial,
        short   idTipoDocumento,
        string? numeroDocumento,
        string? direccion,
        string? telefono,
        string? correo,
        int?    idCategoriaProveedor,
        int?    idEmpleado)
    {
        ValidarRazonSocial(razonSocial);

        RazonSocial          = razonSocial.Trim();
        IdTipoDocumento      = idTipoDocumento;
        NumeroDocumento      = numeroDocumento?.Trim();
        Direccion            = direccion?.Trim();
        Telefono             = telefono?.Trim();
        Correo               = correo?.Trim().ToLowerInvariant();
        IdCategoriaProveedor = idCategoriaProveedor;
        IdEmpleado           = idEmpleado;
    }

    public void EliminarLogico()
    {
        Activo           = false;
        FechaEliminacion = DateTime.Now;
    }

    public void Restaurar()
    {
        Activo           = true;
        FechaEliminacion = null;
    }

    private static void ValidarRazonSocial(string razonSocial)
    {
        if (string.IsNullOrWhiteSpace(razonSocial))
            throw new ProveedorExcepcionDominio("La razón social no puede estar vacía.");
        if (razonSocial.Length > 200)
            throw new ProveedorExcepcionDominio("La razón social no puede superar los 200 caracteres.");
    }
}
