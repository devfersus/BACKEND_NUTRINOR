namespace NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.DTOs;

public record ActualizarLoteProduccionDTO(
    int      IdProducto,
    int      IdAlmacen,
    decimal  CantidadPlanificada,
    DateOnly FechaInicio,
    DateOnly? FechaFin,
    string?  Observacion);
