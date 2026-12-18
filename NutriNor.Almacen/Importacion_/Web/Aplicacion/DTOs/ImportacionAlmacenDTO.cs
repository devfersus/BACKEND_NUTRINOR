using NutriNor.Compartido.Importacion;

namespace NutriNor.Almacen.Importacion_.Web.Aplicacion.DTOs;

/// <summary>Una línea de un movimiento. Las filas con el mismo número de documento forman un solo movimiento.</summary>
public record FilaMovimientoDTO(
    int     Fila,
    string? NumeroDocumento,
    string? Fecha,
    string? TipoOperacion,
    string? Motivo,
    string? AlmacenOrigen,
    string? AlmacenDestino,
    string? Observacion,
    string? Producto,
    string? Unidad,
    string? Cantidad,
    string? CostoUnitario) : IFilaImportada;

/// <summary>
/// Una línea de una solicitud de traslado. Las filas con los mismos almacenes, fecha y observación
/// forman una sola solicitud.
/// </summary>
public record FilaSolicitudTrasladoDTO(
    int     Fila,
    string? AlmacenOrigen,
    string? AlmacenDestino,
    string? Fecha,
    string? Observacion,
    string? Producto,
    string? Unidad,
    string? Cantidad) : IFilaImportada;

/// <summary>Lo contado de un producto, en su unidad. Las filas del mismo almacén van a una sola toma.</summary>
public record FilaConteoDTO(
    int     Fila,
    string? Almacen,
    string? Producto,
    string? Cantidad,
    string? Observacion) : IFilaImportada;
