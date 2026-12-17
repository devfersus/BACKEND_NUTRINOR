using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Excepciones;

namespace NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Entidad;

/// <summary>
/// Insumo/ingrediente dentro de una FormulaBalanceado.
/// Referencia a un Producto del inventario con su cantidad estándar por lote.
/// </summary>
public class FormulaInsumo
{
    public int     IdFormulaInsumo  { get; private set; }
    public int     IdFormula        { get; private set; }
    public int     IdProducto       { get; private set; }
    public int     IdAlmacen        { get; private set; }
    public int     IdUnidadMedida   { get; private set; }
    /// <summary>Cantidad estándar por lote (en la unidad de medida indicada).</summary>
    public decimal Cantidad         { get; private set; }
    public string? Descripcion      { get; private set; }

    public FormulaBalanceado? FormulaNav { get; private set; }

    private FormulaInsumo() { }

    public static FormulaInsumo Crear(
        int     idFormula,
        int     idProducto,
        int     idAlmacen,
        int     idUnidadMedida,
        decimal cantidad,
        string? descripcion)
    {
        if (cantidad <= 0)
            throw new FormulaBalanceadoExcepcionDominio("La cantidad del insumo debe ser mayor a cero.");

        return new FormulaInsumo
        {
            IdFormula      = idFormula,
            IdProducto     = idProducto,
            IdAlmacen      = idAlmacen,
            IdUnidadMedida = idUnidadMedida,
            Cantidad       = cantidad,
            Descripcion    = descripcion?.Trim()
        };
    }

    public void ActualizarCantidad(decimal nuevaCantidad)
    {
        if (nuevaCantidad <= 0)
            throw new FormulaBalanceadoExcepcionDominio("La cantidad debe ser mayor a cero.");
        Cantidad = nuevaCantidad;
    }
}
