namespace NutriNor.Produccion.FormulaBalanceado_.Web.Aplicacion.DTOs;

public record RegistrarFormulaBalanceadoDTO(
    string  Nombre,
    string? Descripcion,
    int     IdProducto,
    List<RegistrarFormulaInsumoDTO> Insumos);

public record RegistrarFormulaInsumoDTO(
    int     IdProducto,
    int     IdAlmacen,
    int     IdUnidadMedida,
    decimal Cantidad,
    string? Descripcion);

public record ActualizarFormulaBalanceadoDTO(
    string  Nombre,
    string? Descripcion,
    int     IdProducto,
    List<RegistrarFormulaInsumoDTO> Insumos);

public record FormulaBalanceadoListadoDTO(
    int     Id,
    string  Nombre,
    string? Descripcion,
    int     IdProducto,
    int     TotalInsumos,
    bool    Activo,
    DateTime FechaRegistro);

public record FormulaBalanceadoDetalleDTO(
    int     Id,
    string  Nombre,
    string? Descripcion,
    int     IdProducto,
    bool    Activo,
    DateTime FechaRegistro,
    List<FormulaInsumoDTO> Insumos);

public record FormulaInsumoDTO(
    int     IdFormulaInsumo,
    int     IdProducto,
    int     IdAlmacen,
    int     IdUnidadMedida,
    decimal Cantidad,
    string? Descripcion);
