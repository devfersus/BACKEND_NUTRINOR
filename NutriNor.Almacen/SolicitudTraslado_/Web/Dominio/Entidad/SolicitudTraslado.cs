using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Excepciones;

namespace NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Entidad;

/// <summary>
/// Solicitud de traslado de mercancías entre almacenes.
/// FK cruzadas (almacenes, usuarios, movimiento) son enteros simples.
/// </summary>
public class SolicitudTraslado
{
    public int       Id                      { get; private set; }
    public int       IdAlmacenOrigen         { get; private set; }
    public int       IdAlmacenDestino        { get; private set; }
    public DateOnly  FechaSolicitud          { get; private set; }
    public DateOnly? FechaAprobacion         { get; private set; }
    public string?   Observacion             { get; private set; }
    public string    Estado                  { get; private set; } = "PENDIENTE";
    public int?      IdMovimientoInventario  { get; private set; }
    public int?      IdUsuarioSolicita       { get; private set; }
    public int?      IdUsuarioAprueba        { get; private set; }
    public DateTime  FechaRegistro           { get; private set; }

    // Colección de detalles
    public ICollection<DetalleSolicitudTraslado> Detalles { get; private set; } = [];

    private SolicitudTraslado() { }

    /// <summary>Crea una nueva solicitud de traslado en estado PENDIENTE.</summary>
    public static SolicitudTraslado Registrar(
        int      idAlmacenOrigen,
        int      idAlmacenDestino,
        DateOnly fechaSolicitud,
        string?  observacion,
        int?     idUsuarioSolicita)
    {
        if (idAlmacenOrigen == idAlmacenDestino)
            throw new SolicitudTrasladoExcepcionDominio("El almacén de origen y destino no pueden ser el mismo.");

        return new SolicitudTraslado
        {
            IdAlmacenOrigen   = idAlmacenOrigen,
            IdAlmacenDestino  = idAlmacenDestino,
            FechaSolicitud    = fechaSolicitud,
            Observacion       = observacion?.Trim(),
            Estado            = "PENDIENTE",
            IdUsuarioSolicita = idUsuarioSolicita,
            FechaRegistro     = DateTime.Now
        };
    }

    public void Aprobar(int? idUsuarioAprueba)
    {
        if (Estado != "PENDIENTE")
            throw new SolicitudTrasladoExcepcionDominio("Solo se puede aprobar una solicitud en estado PENDIENTE.");
        Estado           = "APROBADO";
        FechaAprobacion  = DateOnly.FromDateTime(DateTime.Now);
        IdUsuarioAprueba = idUsuarioAprueba;
    }

    public void Rechazar(int? idUsuarioAprueba)
    {
        if (Estado != "PENDIENTE")
            throw new SolicitudTrasladoExcepcionDominio("Solo se puede rechazar una solicitud en estado PENDIENTE.");
        Estado           = "RECHAZADO";
        IdUsuarioAprueba = idUsuarioAprueba;
    }

    public void Completar(int idMovimientoInventario)
    {
        if (Estado != "APROBADO")
            throw new SolicitudTrasladoExcepcionDominio("Solo se puede completar una solicitud en estado APROBADO.");
        Estado                 = "COMPLETADO";
        IdMovimientoInventario = idMovimientoInventario;
    }

    public void ActualizarObservacion(string? observacion) =>
        Observacion = observacion?.Trim();

    public void AgregarDetalle(DetalleSolicitudTraslado detalle)
    {
        if (Estado != "PENDIENTE")
            throw new SolicitudTrasladoExcepcionDominio("Solo se pueden agregar detalles a una solicitud en estado PENDIENTE.");
        Detalles.Add(detalle);
    }
}
