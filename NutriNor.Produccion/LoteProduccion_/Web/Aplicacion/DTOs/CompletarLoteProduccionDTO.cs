namespace NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.DTOs;

public record CompletarLoteProduccionDTO(
    decimal  CantidadProducida,
    decimal  CostoTotal,
    DateOnly FechaFin
);
