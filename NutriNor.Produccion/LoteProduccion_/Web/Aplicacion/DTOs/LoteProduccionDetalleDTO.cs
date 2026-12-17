namespace NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.DTOs;

public record LoteProduccionDetalleDTO(
    int      IdLoteProduccion,
    string   NumeroLote,
    int      IdProducto,
    int      IdAlmacen,
    decimal  CantidadPlanificada,
    decimal  CantidadProducida,
    DateOnly FechaInicio,
    DateOnly? FechaFin,
    decimal  CostoTotal,
    string   Estado,
    string?  Observacion,
    int?     IdUsuario,
    DateTime FechaRegistro,
    IReadOnlyList<PasoProduccionDetalleDTO> Pasos);

public record PasoProduccionDetalleDTO(
    int       IdPasoProduccion,
    short     NumeroPaso,
    string    Nombre,
    string?   Descripcion,
    DateTime? FechaInicio,
    DateTime? FechaFin,
    string    Estado,
    IReadOnlyList<PasoMateriaPrimaDTO>      MateriasPrimas,
    IReadOnlyList<PasoInsumoDTO>            Insumos,
    IReadOnlyList<PasoProductoProcesadoDTO> ProductosProcesados);

public record PasoMateriaPrimaDTO(
    int     IdPasoMateriaPrima,
    int     IdProducto,
    int     IdAlmacen,
    int     IdUnidadMedida,
    decimal CantidadPlanificada,
    decimal CantidadUsada,
    decimal CostoUnitario);

public record PasoInsumoDTO(
    int     IdPasoInsumo,
    string  Descripcion,
    decimal Cantidad,
    decimal CostoUnitario);

public record PasoProductoProcesadoDTO(
    int     IdPasoProductoProcesado,
    int     IdProducto,
    int     IdAlmacen,
    int     IdUnidadMedida,
    decimal Cantidad,
    int?    IdProductoLote);
