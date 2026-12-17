namespace NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.DTOs;

public record RegistrarLoteProduccionDTO(
    string   NumeroLote,
    int      IdProducto,
    int      IdAlmacen,
    decimal  CantidadPlanificada,
    DateOnly FechaInicio,
    string?  Observacion,
    int?     IdUsuario,
    /// <summary>
    /// Si se proporciona, carga los insumos de la fórmula seleccionada
    /// y crea automáticamente un paso "Preparación de insumos" con ellos.
    /// </summary>
    int?     IdFormula,
    List<AgregarPasoProduccionDTO>? Pasos);
