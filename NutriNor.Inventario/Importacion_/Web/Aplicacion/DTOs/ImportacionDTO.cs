using NutriNor.Compartido.Importacion;

namespace NutriNor.Inventario.Importacion_.Web.Aplicacion.DTOs;

public record FilaProductoDTO(
    int     Fila,
    string? CodigoInterno,
    string? CodigoBarra,
    string? Descripcion,
    string? Categoria,
    string? Unidad,
    string? PrecioVenta,
    string? PrecioCompra,
    string? StockMinimo,
    string? Almacen = null) : IFilaImportada;

public record FilaCategoriaDTO(int Fila, string? Descripcion) : IFilaImportada;

public record FilaAlmacenDTO(int Fila, string? Nombre, string? Ubicacion) : IFilaImportada;

public record FilaUnidadMedidaDTO(int Fila, string? Nombre, string? Abreviatura, string? CodigoSunat) : IFilaImportada;

/// <param name="Detalle">Productos o categorías a los que aplica, separados por punto y coma.</param>
public record FilaDescuentoDTO(
    int     Fila,
    string? Tipo,
    string? Valor,
    string? FechaDesde,
    string? FechaHasta,
    string? LimiteUso,
    string? AplicaA,
    string? Detalle) : IFilaImportada;

/// <param name="Detalle">Productos o categorías a los que aplica, separados por punto y coma.</param>
public record FilaBonificacionDTO(
    int     Fila,
    string? Nombre,
    string? Tipo,
    string? ProductoBonificar,
    string? CantidadBonificacion,
    string? Valor,
    string? EsPorcentaje,
    string? CantidadMinima,
    string? Unidad,
    string? FechaDesde,
    string? FechaHasta,
    string? LimiteUso,
    string? AplicaA,
    string? Detalle) : IFilaImportada;
