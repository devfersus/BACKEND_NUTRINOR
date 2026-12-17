namespace NutriNor.Ventas.Proforma_.Web.Aplicacion.DTOs;

public record ProformaListadoDTO(
    int      Id,
    string   NumeroProforma,
    DateOnly FechaEmision,
    DateOnly? FechaExpiracion,
    int      IdCliente,
    decimal  Total,
    string   Estado,
    int?     IdVenta);
