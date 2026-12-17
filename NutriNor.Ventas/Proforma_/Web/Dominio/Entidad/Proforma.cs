using NutriNor.Ventas.Proforma_.Web.Dominio.Excepciones;

namespace NutriNor.Ventas.Proforma_.Web.Dominio.Entidad;

/// <summary>
/// Proforma de venta. Mapea la tabla "proforma" de PostgreSQL.
/// La columna "numero_proforma" es GENERATED ALWAYS AS → solo lectura.
/// </summary>
public class Proforma
{
    public int      Id               { get; private set; }
    public int      IdSerie          { get; private set; }
    public string   Serie            { get; private set; } = string.Empty;
    public int?     Numero           { get; private set; }
    /// <summary>Columna GENERATED ALWAYS AS en BD. Solo lectura.</summary>
    public string   NumeroProforma   { get; private set; } = string.Empty;
    public int      IdCliente        { get; private set; }   // FK cross-módulo
    public int      IdMoneda         { get; private set; }   // FK cross-módulo
    public DateOnly FechaEmision     { get; private set; }
    public DateOnly? FechaExpiracion { get; private set; }
    public string?  Observacion      { get; private set; }
    public bool     IgvIncluido      { get; private set; } = true;
    public string   TipoImpresion    { get; private set; } = "A4";
    public decimal  Subtotal         { get; private set; }
    public decimal  Igv              { get; private set; }
    public decimal  Total            { get; private set; }
    public string   Estado           { get; private set; } = "PENDIENTE";
    public int?     IdVenta          { get; private set; }
    public string?  ArchivoAdjunto   { get; private set; }
    public int?     IdUsuario        { get; private set; }
    public DateTime FechaRegistro    { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }

    // Navegación
    public ICollection<DetalleProforma> Detalles { get; private set; } = [];

    private Proforma() { }

    public static Proforma Registrar(
        int      idSerie,
        string   serie,
        int      idCliente,
        int      idMoneda,
        DateOnly fechaEmision,
        DateOnly? fechaExpiracion,
        string?  observacion,
        bool     igvIncluido,
        string   tipoImpresion,
        decimal  subtotal,
        decimal  igv,
        decimal  total,
        int?     idUsuario)
    {
        if (total < 0)
            throw new ProformaExcepcionDominio("El total de la proforma no puede ser negativo.");

        return new Proforma
        {
            IdSerie         = idSerie,
            Serie           = serie,
            IdCliente       = idCliente,
            IdMoneda        = idMoneda,
            FechaEmision    = fechaEmision,
            FechaExpiracion = fechaExpiracion,
            Observacion     = observacion?.Trim(),
            IgvIncluido     = igvIncluido,
            TipoImpresion   = tipoImpresion,
            Subtotal        = subtotal,
            Igv             = igv,
            Total           = total,
            Estado          = "PENDIENTE",
            IdUsuario       = idUsuario,
            FechaRegistro   = DateTime.Now
        };
    }

    public void Actualizar(
        DateOnly? fechaExpiracion,
        string?   observacion,
        bool      igvIncluido,
        string    tipoImpresion,
        decimal   subtotal,
        decimal   igv,
        decimal   total)
    {
        if (Estado != "PENDIENTE")
            throw new ProformaExcepcionDominio("Solo se pueden editar proformas en estado PENDIENTE.");
        FechaExpiracion = fechaExpiracion;
        Observacion     = observacion?.Trim();
        IgvIncluido     = igvIncluido;
        TipoImpresion   = tipoImpresion;
        Subtotal        = subtotal;
        Igv             = igv;
        Total           = total;
    }

    public void Concretar(int idVenta)
    {
        if (Estado != "PENDIENTE")
            throw new ProformaExcepcionDominio("Solo se puede concretar una proforma en estado PENDIENTE.");
        Estado  = "CONCRETADO";
        IdVenta = idVenta;
    }

    public void EliminarLogico()
    {
        if (Estado == "ELIMINADA")
            throw new ProformaExcepcionDominio("La proforma ya se encuentra eliminada.");
        Estado           = "ELIMINADA";
        FechaEliminacion = DateTime.Now;
    }

    public void ActualizarArchivo(string? rutaArchivo) => ArchivoAdjunto = rutaArchivo;

    public void AsignarNumero(int numero)
    {
        if (Numero.HasValue)
            throw new ProformaExcepcionDominio("La proforma ya tiene un número asignado.");
        Numero = numero;
    }
}
