namespace NutriNor.Almacen.TomaInventario_.Web.Aplicacion.DTOs;

public record HistorialTomaInventarioDTO(
    int      Id,
    int      IdTomaInventario,
    int      IdProducto,
    decimal  StockAntes,
    decimal  StockDespues,
    DateTime Fecha);
