using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Contactos.Cliente_.Web.Dominio.Excepciones;

namespace NutriNor.Contactos.Cliente_.Web.Dominio.Entidad;

/// <summary>
/// Entidad Cliente. Mapea la tabla "cliente" de PostgreSQL.
/// Los triggers de BD gestionan slug y auditoría automática.
/// </summary>
public class Cliente
{
    public int      Id                    { get; private set; }
    public string   NombreCompleto        { get; private set; } = default!;
    public short    IdTipoDocumento       { get; private set; }
    public string?  NumeroDocumento       { get; private set; }
    public char     TipoCliente           { get; private set; } = '2'; // '1'=jurídico '2'=natural
    public string?  Correo                { get; private set; }
    public string?  Telefono              { get; private set; }
    public string?  Direccion             { get; private set; }
    public string?  Referencia            { get; private set; }
    public string?  Ubigeo                { get; private set; }
    public short?   EstadoCivil           { get; private set; } // 1=soltero 2=casado 3=otros
    public char?    Sexo                  { get; private set; } // M F O
    public DateOnly? FechaNacimiento      { get; private set; }
    public string?  Encargado             { get; private set; }
    public int?     IdCategoriaCliente    { get; private set; }
    public int?     IdSubcategoriaCliente { get; private set; }
    public decimal? LineaCredito          { get; private set; }
    public string?  Imagen                { get; private set; }
    public string?  Slug                  { get; private set; }
    public bool     Activo                { get; private set; } = true;
    public DateTime FechaRegistro         { get; private set; }
    public DateTime? FechaEliminacion     { get; private set; }

    // Navegación
    public TipoDocumento?    TipoDocumentoNav      { get; private set; }
    public CategoriaCliente? CategoriaClienteNav   { get; private set; }
    public ICollection<ClienteCorreo>    Correos    { get; private set; } = [];
    public ICollection<ClienteDireccion> Direcciones{ get; private set; } = [];

    private Cliente() { }

    /// <summary>Crea un nuevo cliente. La BD asigna id y fecha_registro.</summary>
    public static Cliente Registrar(
        string  nombreCompleto,
        short   idTipoDocumento,
        string? numeroDocumento,
        char    tipoCliente,
        string? correo,
        string? telefono,
        string? direccion,
        string? referencia,
        string? ubigeo,
        short?  estadoCivil,
        char?   sexo,
        DateOnly? fechaNacimiento,
        string? encargado,
        int?    idCategoriaCliente,
        int?    idSubcategoriaCliente,
        decimal? lineaCredito)
    {
        ValidarNombre(nombreCompleto);
        ValidarTipoCliente(tipoCliente);

        return new Cliente
        {
            NombreCompleto        = nombreCompleto.Trim(),
            IdTipoDocumento       = idTipoDocumento,
            NumeroDocumento       = numeroDocumento?.Trim(),
            TipoCliente           = tipoCliente,
            Correo                = correo?.Trim().ToLowerInvariant(),
            Telefono              = telefono?.Trim(),
            Direccion             = direccion?.Trim(),
            Referencia            = referencia?.Trim(),
            Ubigeo                = ubigeo,
            EstadoCivil           = estadoCivil,
            Sexo                  = sexo,
            FechaNacimiento       = fechaNacimiento,
            Encargado             = encargado?.Trim(),
            IdCategoriaCliente    = idCategoriaCliente,
            IdSubcategoriaCliente = idSubcategoriaCliente,
            LineaCredito          = lineaCredito,
            Activo                = true,
            FechaRegistro         = DateTime.Now
        };
    }

    public void Actualizar(
        string  nombreCompleto,
        short   idTipoDocumento,
        string? numeroDocumento,
        char    tipoCliente,
        string? correo,
        string? telefono,
        string? direccion,
        string? referencia,
        string? ubigeo,
        short?  estadoCivil,
        char?   sexo,
        DateOnly? fechaNacimiento,
        string? encargado,
        int?    idCategoriaCliente,
        int?    idSubcategoriaCliente,
        decimal? lineaCredito,
        string? imagen)
    {
        ValidarNombre(nombreCompleto);
        ValidarTipoCliente(tipoCliente);

        NombreCompleto        = nombreCompleto.Trim();
        IdTipoDocumento       = idTipoDocumento;
        NumeroDocumento       = numeroDocumento?.Trim();
        TipoCliente           = tipoCliente;
        Correo                = correo?.Trim().ToLowerInvariant();
        Telefono              = telefono?.Trim();
        Direccion             = direccion?.Trim();
        Referencia            = referencia?.Trim();
        Ubigeo                = ubigeo;
        EstadoCivil           = estadoCivil;
        Sexo                  = sexo;
        FechaNacimiento       = fechaNacimiento;
        Encargado             = encargado?.Trim();
        IdCategoriaCliente    = idCategoriaCliente;
        IdSubcategoriaCliente = idSubcategoriaCliente;
        LineaCredito          = lineaCredito;
        Imagen                = imagen;
    }

    public void ActualizarImagen(string? rutaImagen) => Imagen = rutaImagen;

    public void EliminarLogico()
    {
        Activo            = false;
        FechaEliminacion  = DateTime.Now;
    }

    public void Restaurar()
    {
        Activo           = true;
        FechaEliminacion = null;
    }

    // ── Validaciones de dominio ──────────────────────────────────────────
    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ClienteExcepcionDominio("El nombre del cliente no puede estar vacío.");
        if (nombre.Length > 200)
            throw new ClienteExcepcionDominio("El nombre no puede superar los 200 caracteres.");
    }

    private static void ValidarTipoCliente(char tipo)
    {
        if (tipo != '1' && tipo != '2')
            throw new ClienteExcepcionDominio("El tipo de cliente debe ser '1' (jurídico) o '2' (natural).");
    }
}
