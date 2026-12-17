namespace NutriNor.Almacen.TomaInventario_.Web.Dominio.Entidad;

/// <summary>
/// Historial de ajustes generados por una toma de inventario.
/// FK cruzadas: id_producto es entero simple.
/// </summary>
public class HistorialTomaInventario
{
    public int      Id               { get; private set; }
    public int      IdTomaInventario { get; private set; }
    public int      IdProducto       { get; private set; }
    public decimal  StockAntes       { get; private set; }
    public decimal  StockDespues     { get; private set; }
    public DateTime Fecha            { get; private set; }
    /// <summary>CREAR, INICIAR, ACTUALIZAR, PROCESAR, AJUSTAR o ANULAR (check de la tabla).</summary>
    public string   Accion           { get; private set; } = "AJUSTAR";
    public string   Descripcion      { get; private set; } = string.Empty;
    public int?     IdUsuario        { get; private set; }

    // Navegación
    public TomaInventario? TomaInventarioNav { get; private set; }

    private HistorialTomaInventario() { }

    public static HistorialTomaInventario Registrar(
        int      idTomaInventario,
        int      idProducto,
        decimal  stockAntes,
        decimal  stockDespues,
        int?     idUsuario = null)
    {
        return new HistorialTomaInventario
        {
            IdTomaInventario = idTomaInventario,
            IdProducto       = idProducto,
            StockAntes       = stockAntes,
            StockDespues     = stockDespues,
            Fecha            = DateTime.Now,
            Accion           = "AJUSTAR",
            Descripcion      = $"Ajuste por toma de inventario: {stockAntes:0.####} -> {stockDespues:0.####}",
            IdUsuario        = idUsuario
        };
    }
}
