namespace NutriNor.Almacen.TomaInventario_.Web.Aplicacion.DTOs;

public record TomaInventarioListadoDTO(
    int       Id,
    int       IdAlmacen,
    DateTime  FechaInicio,
    DateTime? FechaFin,
    string    Estado,
    DateTime  FechaRegistro);

public record TomaInventarioDetalleDTO(
    int                            Id,
    int                            IdAlmacen,
    DateTime                       FechaInicio,
    DateTime?                      FechaFin,
    string?                        Observacion,
    string                         Estado,
    int?                           IdUsuario,
    DateTime                       FechaRegistro,
    List<DetalleTomaInventarioDTO>  Detalles,
    List<HistorialTomaInventarioDTO> Historial);

public record AbrirTomaInventarioDTO(
    int     IdAlmacen,
    string? Observacion,
    int?    IdUsuario);
