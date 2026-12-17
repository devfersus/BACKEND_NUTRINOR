namespace NutriNor.Compras.OrdenCompra_.Web.Aplicacion.DTOs;

public record OrdenCompraListadoDTO(
    int      Id,
    string   Serie,
    int      Correlativo,
    string?  NumeroComprobante,
    int      IdProveedor,
    DateOnly FechaOrden,
    decimal  Total,
    string   Estado,
    DateTime FechaRegistro);
