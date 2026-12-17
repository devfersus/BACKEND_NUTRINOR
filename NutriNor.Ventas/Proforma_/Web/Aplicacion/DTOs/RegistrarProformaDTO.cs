namespace NutriNor.Ventas.Proforma_.Web.Aplicacion.DTOs;

public record RegistrarProformaDTO(
    int      IdSerie,
    string   Serie,
    int      IdCliente,
    int      IdMoneda,
    DateOnly FechaEmision,
    DateOnly? FechaExpiracion,
    string?  Observacion,
    bool     IgvIncluido,
    string   TipoImpresion,
    decimal  Subtotal,
    decimal  Igv,
    decimal  Total,
    int?     IdUsuario,
    List<RegistrarDetalleProformaDTO> Detalles);

public record RegistrarDetalleProformaDTO(
    short   NumeroItem,
    int     IdProducto,
    int     IdAlmacen,
    int     IdUnidadMedida,
    short   IdAfectacionIgv,
    decimal Cantidad,
    decimal PrecioUnitario,
    decimal Descuento);

public record ActualizarProformaDTO(
    DateOnly? FechaExpiracion,
    string?   Observacion,
    bool      IgvIncluido,
    string    TipoImpresion,
    decimal   Subtotal,
    decimal   Igv,
    decimal   Total);
