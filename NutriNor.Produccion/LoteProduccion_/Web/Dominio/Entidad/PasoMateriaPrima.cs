using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Excepciones;

namespace NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

/// <summary>
/// Entidad PasoMateriaPrima. Mapea la tabla "paso_materia_prima" de PostgreSQL.
/// Representa una materia prima requerida en un paso de producción.
/// </summary>
public class PasoMateriaPrima
{
    public int     IdPasoMateriaPrima  { get; private set; }
    public int     IdPasoProduccion    { get; private set; }
    public int     IdProducto          { get; private set; }   // FK cross-módulo
    public int     IdAlmacen           { get; private set; }   // FK cross-módulo
    public int     IdUnidadMedida      { get; private set; }   // FK cross-módulo
    public decimal CantidadPlanificada { get; private set; }
    public decimal CantidadUsada       { get; private set; }
    public decimal CostoUnitario       { get; private set; }

    // Navegación
    public PasoProduccion? PasoProduccionNav { get; private set; }

    private PasoMateriaPrima() { }

    /// <summary>Crea una nueva materia prima para un paso de producción.</summary>
    public static PasoMateriaPrima Registrar(
        int     idPasoProduccion,
        int     idProducto,
        int     idAlmacen,
        int     idUnidadMedida,
        decimal cantidadPlanificada,
        decimal costoUnitario)
    {
        ValidarCantidad(cantidadPlanificada, "planificada");
        ValidarCosto(costoUnitario);

        return new PasoMateriaPrima
        {
            IdPasoProduccion    = idPasoProduccion,
            IdProducto          = idProducto,
            IdAlmacen           = idAlmacen,
            IdUnidadMedida      = idUnidadMedida,
            CantidadPlanificada = cantidadPlanificada,
            CantidadUsada       = 0,
            CostoUnitario       = costoUnitario
        };
    }

    public void Actualizar(
        int     idProducto,
        int     idAlmacen,
        int     idUnidadMedida,
        decimal cantidadPlanificada,
        decimal costoUnitario)
    {
        ValidarCantidad(cantidadPlanificada, "planificada");
        ValidarCosto(costoUnitario);

        IdProducto          = idProducto;
        IdAlmacen           = idAlmacen;
        IdUnidadMedida      = idUnidadMedida;
        CantidadPlanificada = cantidadPlanificada;
        CostoUnitario       = costoUnitario;
    }

    public void RegistrarUso(decimal cantidadUsada)
    {
        if (cantidadUsada < 0)
            throw new LoteProduccionExcepcionDominio("La cantidad usada no puede ser negativa.");
        CantidadUsada = cantidadUsada;
    }

    // ── Validaciones de dominio ──────────────────────────────────────────
    private static void ValidarCantidad(decimal cantidad, string tipo)
    {
        if (cantidad <= 0)
            throw new LoteProduccionExcepcionDominio(
                $"La cantidad {tipo} de materia prima debe ser mayor a cero.");
    }

    private static void ValidarCosto(decimal costo)
    {
        if (costo < 0)
            throw new LoteProduccionExcepcionDominio("El costo unitario no puede ser negativo.");
    }
}
