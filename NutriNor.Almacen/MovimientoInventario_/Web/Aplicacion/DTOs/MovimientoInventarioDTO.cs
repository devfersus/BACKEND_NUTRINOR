namespace NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.DTOs;

public record MovimientoInventarioListadoDTO(
    int      Id,
    short    IdTipoOperacion,
    int?     IdMotivoMovimiento,
    int?     IdAlmacenOrigen,
    int?     IdAlmacenDestino,
    DateTime Fecha,
    string?  NumeroDocumento,
    string   Estado,
    string?  Origen,
    DateTime FechaRegistro);

public record MovimientoInventarioDetalleDTO(
    int                          Id,
    short                        IdTipoOperacion,
    int?                         IdMotivoMovimiento,
    int?                         IdAlmacenOrigen,
    int?                         IdAlmacenDestino,
    DateTime                     Fecha,
    string?                      NumeroDocumento,
    string?                      Observacion,
    string                       Estado,
    int?                         IdOrigen,
    string?                      Origen,
    int?                         IdUsuario,
    DateTime                     FechaRegistro,
    List<DetalleMovimientoDTO>   Detalles);

public record RegistrarMovimientoInventarioDTO(
    short                              IdTipoOperacion,
    int?                               IdMotivoMovimiento,
    int?                               IdAlmacenOrigen,
    int?                               IdAlmacenDestino,
    DateTime                           Fecha,
    string?                            NumeroDocumento,
    string?                            Observacion,
    int?                               IdOrigen,
    string?                            Origen,
    int?                               IdUsuario,
    List<RegistrarDetalleMovimientoDTO> Detalles);

public record ActualizarMovimientoInventarioDTO(
    string?  NumeroDocumento,
    string?  Observacion);
