namespace NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.DTOs;

public record SolicitudTrasladoListadoDTO(
    int      Id,
    int      IdAlmacenOrigen,
    int      IdAlmacenDestino,
    DateOnly FechaSolicitud,
    string   Estado,
    DateTime FechaRegistro);

public record SolicitudTrasladoDetalleDTO(
    int                                  Id,
    int                                  IdAlmacenOrigen,
    int                                  IdAlmacenDestino,
    DateOnly                             FechaSolicitud,
    DateOnly?                            FechaAprobacion,
    string?                              Observacion,
    string                               Estado,
    int?                                 IdMovimientoInventario,
    int?                                 IdUsuarioSolicita,
    int?                                 IdUsuarioAprueba,
    DateTime                             FechaRegistro,
    List<DetalleSolicitudTrasladoDTO>    Detalles);

public record RegistrarSolicitudTrasladoDTO(
    int                                       IdAlmacenOrigen,
    int                                       IdAlmacenDestino,
    DateOnly                                  FechaSolicitud,
    string?                                   Observacion,
    int?                                      IdUsuarioSolicita,
    List<RegistrarDetalleSolicitudTrasladoDTO> Detalles);

public record AprobarSolicitudTrasladoDTO(int? IdUsuarioAprueba);

public record RechazarSolicitudTrasladoDTO(int? IdUsuarioAprueba);

/// <summary>
/// Completa la solicitud. Si IdMovimientoInventario es null o 0 se crea y aplica la transferencia
/// con los productos de la solicitud; si se envía, debe ser una transferencia APLICADA entre los mismos almacenes.
/// </summary>
public record CompletarSolicitudTrasladoDTO(int? IdMovimientoInventario, int? IdUsuario = null);
