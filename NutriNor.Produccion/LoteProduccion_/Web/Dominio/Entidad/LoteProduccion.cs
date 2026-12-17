using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Excepciones;

namespace NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

/// <summary>
/// Entidad LoteProduccion. Mapea la tabla "lote_produccion" de PostgreSQL.
/// Un lote representa una orden de producción para un producto determinado.
/// </summary>
public class LoteProduccion
{
    public int      IdLoteProduccion   { get; private set; }
    public string   NumeroLote         { get; private set; } = default!;
    public int      IdProducto         { get; private set; }   // FK cross-módulo
    public int      IdAlmacen          { get; private set; }   // FK cross-módulo (almacén destino)
    public decimal  CantidadPlanificada{ get; private set; }
    public decimal  CantidadProducida  { get; private set; }
    public DateOnly FechaInicio        { get; private set; }
    public DateOnly? FechaFin          { get; private set; }
    public decimal  CostoTotal         { get; private set; }
    public string   Estado             { get; private set; } = "PLANIFICADO";
    public string?  Observacion        { get; private set; }
    public int?     IdUsuario          { get; private set; }
    public DateTime FechaRegistro      { get; private set; }

    // Navegación
    public ICollection<PasoProduccion> Pasos { get; private set; } = [];

    private LoteProduccion() { }

    /// <summary>Crea un nuevo lote de producción en estado PLANIFICADO.</summary>
    public static LoteProduccion Registrar(
        string   numeroLote,
        int      idProducto,
        int      idAlmacen,
        decimal  cantidadPlanificada,
        DateOnly fechaInicio,
        string?  observacion,
        int?     idUsuario)
    {
        ValidarNumeroLote(numeroLote);
        ValidarCantidad(cantidadPlanificada);

        return new LoteProduccion
        {
            NumeroLote          = numeroLote.Trim().ToUpperInvariant(),
            IdProducto          = idProducto,
            IdAlmacen           = idAlmacen,
            CantidadPlanificada = cantidadPlanificada,
            CantidadProducida   = 0,
            FechaInicio         = fechaInicio,
            CostoTotal          = 0,
            Estado              = "PLANIFICADO",
            Observacion         = observacion?.Trim(),
            IdUsuario           = idUsuario,
            FechaRegistro       = DateTime.Now
        };
    }

    public void Actualizar(
        int      idProducto,
        int      idAlmacen,
        decimal  cantidadPlanificada,
        DateOnly fechaInicio,
        DateOnly? fechaFin,
        string?  observacion)
    {
        ValidarCantidad(cantidadPlanificada);
        ValidarEstadoParaEdicion();

        IdProducto          = idProducto;
        IdAlmacen           = idAlmacen;
        CantidadPlanificada = cantidadPlanificada;
        FechaInicio         = fechaInicio;
        FechaFin            = fechaFin;
        Observacion         = observacion?.Trim();
    }

    public void IniciarProceso()
    {
        if (Estado != "PLANIFICADO")
            throw new LoteProduccionExcepcionDominio(
                $"Solo se puede iniciar un lote en estado PLANIFICADO. Estado actual: {Estado}.");
        Estado = "EN_PROCESO";
    }

    public void Completar(decimal cantidadProducida, decimal costoTotal, DateOnly fechaFin)
    {
        if (Estado != "EN_PROCESO")
            throw new LoteProduccionExcepcionDominio(
                $"Solo se puede completar un lote en estado EN_PROCESO. Estado actual: {Estado}.");
        if (cantidadProducida < 0)
            throw new LoteProduccionExcepcionDominio("La cantidad producida no puede ser negativa.");

        CantidadProducida = cantidadProducida;
        CostoTotal        = costoTotal;
        FechaFin          = fechaFin;
        Estado            = "COMPLETADO";
    }

    public void Anular()
    {
        if (Estado == "COMPLETADO")
            throw new LoteProduccionExcepcionDominio("No se puede anular un lote ya completado.");
        Estado = "ANULADO";
    }

    public void ActualizarCostoTotal(decimal costoTotal)
    {
        if (costoTotal < 0)
            throw new LoteProduccionExcepcionDominio("El costo total no puede ser negativo.");
        CostoTotal = costoTotal;
    }

    // ── Validaciones de dominio ──────────────────────────────────────────
    private static void ValidarNumeroLote(string numeroLote)
    {
        if (string.IsNullOrWhiteSpace(numeroLote))
            throw new LoteProduccionExcepcionDominio("El número de lote no puede estar vacío.");
        if (numeroLote.Length > 30)
            throw new LoteProduccionExcepcionDominio("El número de lote no puede superar 30 caracteres.");
    }

    private static void ValidarCantidad(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new LoteProduccionExcepcionDominio("La cantidad planificada debe ser mayor a cero.");
    }

    private void ValidarEstadoParaEdicion()
    {
        if (Estado == "COMPLETADO" || Estado == "ANULADO")
            throw new LoteProduccionExcepcionDominio(
                $"No se puede modificar un lote en estado {Estado}.");
    }
}
