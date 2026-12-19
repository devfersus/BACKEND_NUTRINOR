namespace NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;

public record ProductoListadoDTO(
    int      Id,
    string   Descripcion,
    short    IdTipoProducto,
    int?     IdCategoria,
    int      IdUnidadMedida,
    string?  CodigoBarra,
    string?  CodigoInterno,
    decimal  PrecioVenta,
    decimal  PrecioCompra,
    decimal  CostoPromedio,
    bool     Activo,
    int?     IdAlmacen);
