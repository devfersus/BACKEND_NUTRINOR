namespace NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Entidad;

/// <summary>
/// Línea de un movimiento de inventario.
/// FK cruzadas: id_producto, id_unidad_medida, id_producto_lote son enteros simples.
/// </summary>
public class DetalleMovimiento
{
    public int      Id               { get; private set; }
    public int      IdMovimiento     { get; private set; }
    public short    NumeroItem       { get; private set; }
    public int      IdProducto       { get; private set; }
    public int      IdUnidadMedida   { get; private set; }
    public decimal  Cantidad         { get; private set; }
    public decimal  CantidadBase     { get; private set; }
    public decimal  CostoUnitario    { get; private set; }
    public int?     IdProductoLote   { get; private set; }

    // Navegación
    public MovimientoInventario? MovimientoNav { get; private set; }

    private DetalleMovimiento() { }

    public static DetalleMovimiento Crear(
        short   numeroItem,
        int     idProducto,
        int     idUnidadMedida,
        decimal cantidad,
        decimal cantidadBase    = 0,
        decimal costoUnitario   = 0,
        int?    idProductoLote  = null)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero.");

        return new DetalleMovimiento
        {
            NumeroItem      = numeroItem,
            IdProducto      = idProducto,
            IdUnidadMedida  = idUnidadMedida,
            Cantidad        = cantidad,
            CantidadBase    = cantidadBase,
            CostoUnitario   = costoUnitario,
            IdProductoLote  = idProductoLote
        };
    }

    public void ActualizarCantidad(decimal cantidad, decimal cantidadBase)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero.");
        Cantidad     = cantidad;
        CantidadBase = cantidadBase;
    }

    public void ActualizarCosto(decimal costoUnitario) =>
        CostoUnitario = costoUnitario;
}
