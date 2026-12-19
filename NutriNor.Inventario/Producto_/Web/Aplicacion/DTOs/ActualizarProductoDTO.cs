namespace NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;

public record ActualizarProductoDTO(
    string   Descripcion,
    short    IdTipoProducto,
    int?     IdCategoria,
    int      IdUnidadMedida,
    string?  CodigoBarra,
    string?  CodigoInterno,
    string?  IdUnidadSunat,
    decimal  PrecioVenta,
    decimal  PrecioCompra,
    decimal  PorcentajeGanancia,
    decimal  StockMinimo,
    decimal? StockMaximo,
    short    IdTipoImpuestoVenta,
    bool     AfectoIcbper,
    int?     IdAlmacen = null);
