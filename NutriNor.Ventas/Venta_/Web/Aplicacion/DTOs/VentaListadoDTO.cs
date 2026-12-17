namespace NutriNor.Ventas.Venta_.Web.Aplicacion.DTOs;

public record VentaListadoDTO(
    int      Id,
    string   NumeroComprobante,
    string   NombreTipoComprobante,
    DateOnly FechaEmision,
    int      IdCliente,
    string?  NombreCliente,
    string?  DocumentoCliente,
    decimal  Total,
    decimal  SaldoPendiente,
    string   Estado,
    bool     EsCredito);
