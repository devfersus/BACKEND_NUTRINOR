namespace NutriNor.Inventario.Bonificacion_.Web.Aplicacion.DTOs;

public record RegistrarBonificacionDTO(
    string   Nombre,
    char     TipoBonificacion,       // 'P' | 'M'
    int?     IdProductoBonificacion,
    decimal? CantidadBonificacion,
    decimal? ValorBonificacion,
    bool     EsPorcentaje,
    decimal  CantidadMinima,
    int      IdUnidadMedida,
    DateOnly FechaDesde,
    DateOnly FechaHasta,
    int?     LimiteUso,
    char     AplicarA,               // 'P' | 'C'
    List<int> IdProductos,
    List<int> IdCategorias);

public record ActualizarBonificacionDTO(
    string   Nombre,
    decimal? ValorBonificacion,
    decimal? CantidadBonificacion,
    decimal  CantidadMinima,
    DateOnly FechaDesde,
    DateOnly FechaHasta,
    int?     LimiteUso,
    List<int> IdProductos,
    List<int> IdCategorias);

public record BonificacionListadoDTO(
    int      Id,
    string   Nombre,
    char     TipoBonificacion,
    decimal  CantidadMinima,
    int      IdUnidadMedida,
    DateOnly FechaDesde,
    DateOnly FechaHasta,
    int?     LimiteUso,
    int      VecesUsado,
    char     AplicarA,
    bool     Activo,
    DateTime FechaCreacion);

public record BonificacionDetalleDTO(
    int      Id,
    string   Nombre,
    char     TipoBonificacion,
    int?     IdProductoBonificacion,
    decimal? CantidadBonificacion,
    decimal? ValorBonificacion,
    bool     EsPorcentaje,
    decimal  CantidadMinima,
    int      IdUnidadMedida,
    DateOnly FechaDesde,
    DateOnly FechaHasta,
    int?     LimiteUso,
    int      VecesUsado,
    char     AplicarA,
    bool     Activo,
    DateTime FechaCreacion,
    List<int> IdProductos,
    List<int> IdCategorias);
