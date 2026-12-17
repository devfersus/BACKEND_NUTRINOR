namespace NutriNor.Compras.Compra_.Web.Aplicacion.DTOs;

public record CompraListadoDTO(
    int      Id,
    int      IdProveedor,
    string   TipoCompra,
    DateOnly FechaCompra,
    short    IdTipoDocumentoCompra,
    string?  NumeroDocumento,
    decimal  Total,
    decimal  MontoPagado,
    decimal  SaldoPendiente,
    string   Estado,
    bool     StockAplicado,
    bool     Verificado,
    DateTime FechaRegistro);
