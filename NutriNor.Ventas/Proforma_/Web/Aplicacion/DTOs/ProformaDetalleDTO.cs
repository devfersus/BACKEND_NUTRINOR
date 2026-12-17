namespace NutriNor.Ventas.Proforma_.Web.Aplicacion.DTOs;

public record ProformaDetalleDTO(
    int       Id,
    int       IdSerie,
    string    Serie,
    int?      Numero,
    string    NumeroProforma,
    int       IdCliente,
    int       IdMoneda,
    DateOnly  FechaEmision,
    DateOnly? FechaExpiracion,
    string?   Observacion,
    bool      IgvIncluido,
    string    TipoImpresion,
    decimal   Subtotal,
    decimal   Igv,
    decimal   Total,
    string    Estado,
    int?      IdVenta,
    string?   ArchivoAdjunto,
    int?      IdUsuario,
    DateTime  FechaRegistro,
    List<DetalleProformaDTO> Detalles);

public record DetalleProformaDTO(
    int     Id,
    short   NumeroItem,
    int     IdProducto,
    int     IdAlmacen,
    int     IdUnidadMedida,
    short   IdAfectacionIgv,
    decimal Cantidad,
    decimal PrecioUnitario,
    decimal Descuento,
    decimal Importe);
