using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Excepciones;

namespace NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

/// <summary>
/// Entidad PasoInsumo. Mapea la tabla "paso_insumo" de PostgreSQL.
/// Representa un insumo/recurso adicional (no inventariable) utilizado en un paso.
/// </summary>
public class PasoInsumo
{
    public int     IdPasoInsumo      { get; private set; }
    public int     IdPasoProduccion  { get; private set; }
    public string  Descripcion       { get; private set; } = default!;
    public decimal Cantidad          { get; private set; }
    public decimal CostoUnitario     { get; private set; }

    // Navegación
    public PasoProduccion? PasoProduccionNav { get; private set; }

    private PasoInsumo() { }

    /// <summary>Crea un nuevo insumo para un paso de producción.</summary>
    public static PasoInsumo Registrar(
        int     idPasoProduccion,
        string  descripcion,
        decimal cantidad,
        decimal costoUnitario)
    {
        ValidarDescripcion(descripcion);
        ValidarCantidad(cantidad);
        ValidarCosto(costoUnitario);

        return new PasoInsumo
        {
            IdPasoProduccion = idPasoProduccion,
            Descripcion      = descripcion.Trim(),
            Cantidad         = cantidad,
            CostoUnitario    = costoUnitario
        };
    }

    public void Actualizar(string descripcion, decimal cantidad, decimal costoUnitario)
    {
        ValidarDescripcion(descripcion);
        ValidarCantidad(cantidad);
        ValidarCosto(costoUnitario);

        Descripcion   = descripcion.Trim();
        Cantidad      = cantidad;
        CostoUnitario = costoUnitario;
    }

    // ── Validaciones de dominio ──────────────────────────────────────────
    private static void ValidarDescripcion(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new LoteProduccionExcepcionDominio("La descripción del insumo no puede estar vacía.");
        if (descripcion.Length > 120)
            throw new LoteProduccionExcepcionDominio("La descripción del insumo no puede superar 120 caracteres.");
    }

    private static void ValidarCantidad(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new LoteProduccionExcepcionDominio("La cantidad del insumo debe ser mayor a cero.");
    }

    private static void ValidarCosto(decimal costo)
    {
        if (costo < 0)
            throw new LoteProduccionExcepcionDominio("El costo unitario del insumo no puede ser negativo.");
    }
}
