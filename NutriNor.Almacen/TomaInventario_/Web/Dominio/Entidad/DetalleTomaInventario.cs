namespace NutriNor.Almacen.TomaInventario_.Web.Dominio.Entidad;

/// <summary>
/// Línea de toma de inventario.
/// La columna 'diferencia' es GENERATED ALWAYS AS (stock_contado - stock_sistema) STORED
/// → se mapea con ValueGeneratedOnAddOrUpdate() y private set.
/// FK cruzada: id_producto es entero simple.
/// </summary>
public class DetalleTomaInventario
{
    public int      Id               { get; private set; }
    public int      IdTomaInventario { get; private set; }
    public int      IdProducto       { get; private set; }
    public decimal  StockSistema     { get; private set; }
    public decimal? StockContado     { get; private set; }

    /// <summary>Columna generada en BD: stock_contado - stock_sistema.</summary>
    public decimal? Diferencia       { get; private set; }  // ValueGeneratedOnAddOrUpdate

    public bool     Ajustado         { get; private set; }

    // Navegación
    public TomaInventario? TomaInventarioNav { get; private set; }

    private DetalleTomaInventario() { }

    public static DetalleTomaInventario Crear(
        int     idTomaInventario,
        int     idProducto,
        decimal stockSistema)
    {
        return new DetalleTomaInventario
        {
            IdTomaInventario = idTomaInventario,
            IdProducto       = idProducto,
            StockSistema     = stockSistema,
            StockContado     = null,
            Ajustado         = false
        };
    }

    public void RegistrarConteo(decimal stockContado)
    {
        StockContado = stockContado;
    }

    public void MarcarAjustado() => Ajustado = true;
}
