namespace NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.DTOs;

public record LoteProduccionListadoDTO(
    int      IdLoteProduccion,
    string   NumeroLote,
    int      IdProducto,
    int      IdAlmacen,
    decimal  CantidadPlanificada,
    decimal  CantidadProducida,
    DateOnly FechaInicio,
    DateOnly? FechaFin,
    decimal  CostoTotal,
    string   Estado,
    DateTime FechaRegistro);
