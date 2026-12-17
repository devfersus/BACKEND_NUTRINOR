namespace NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.DTOs;

public record AgregarPasoProduccionDTO(
    short   NumeroPaso,
    string  Nombre,
    string? Descripcion,
    int?    IdUsuario,
    List<AgregarPasoMateriaPrimaDTO>?      MateriasPrimas,
    List<AgregarPasoInsumoDTO>?            Insumos,
    List<AgregarPasoProductoProcesadoDTO>? ProductosProcesados);

public record AgregarPasoMateriaPrimaDTO(
    int     IdProducto,
    int     IdAlmacen,
    int     IdUnidadMedida,
    decimal CantidadPlanificada,
    decimal CostoUnitario);

public record AgregarPasoInsumoDTO(
    string  Descripcion,
    decimal Cantidad,
    decimal CostoUnitario);

public record AgregarPasoProductoProcesadoDTO(
    int     IdProducto,
    int     IdAlmacen,
    int     IdUnidadMedida,
    decimal Cantidad,
    int?    IdProductoLote);
