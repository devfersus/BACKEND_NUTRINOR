using NutriNor.Inventario.Kardex_.Web.Dominio.Excepciones;

namespace NutriNor.Inventario.Kardex_.Web.Dominio.Entidad;

/// <summary>
/// Movimiento de inventario (tabla kardex).
/// origen: 'COMPRA' | 'VENTA' | 'AJUSTE' | 'TRASLADO' | 'PRODUCCION'
/// tipo_movimiento: 'E' (entrada) | 'S' (salida)
/// id_producto, id_almacen e id_producto_lote son FKs hacia el mismo módulo.
/// </summary>
public class Kardex
{
    public int      Id              { get; private set; }
    public int      IdProducto      { get; private set; }
    public int      IdAlmacen       { get; private set; }
    public int?     IdProductoLote  { get; private set; }
    public DateTime FechaHora       { get; private set; }
    public char     TipoMovimiento  { get; private set; }   // 'E' | 'S'
    public string   Origen          { get; private set; } = default!;
    public int?     IdOrigen        { get; private set; }
    public string?  Descripcion     { get; private set; }
    public decimal  Cantidad        { get; private set; }
    public decimal  PrecioCompra    { get; private set; }
    public decimal  Saldo           { get; private set; }

    private static readonly HashSet<string> OrigenesValidos =
        ["COMPRA", "VENTA", "AJUSTE", "TRASLADO", "PRODUCCION"];

    private Kardex() { }

    /// <summary>Crea un nuevo movimiento de kardex.</summary>
    public static Kardex Registrar(
        int      idProducto,
        int      idAlmacen,
        int?     idProductoLote,
        char     tipoMovimiento,
        string   origen,
        int?     idOrigen,
        string?  descripcion,
        decimal  cantidad,
        decimal  precioCompra,
        decimal  saldo)
    {
        ValidarTipoMovimiento(tipoMovimiento);
        ValidarOrigen(origen);
        if (cantidad <= 0)
            throw new KardexExcepcionDominio("La cantidad del movimiento debe ser mayor que cero.");
        if (precioCompra < 0)
            throw new KardexExcepcionDominio("El precio de compra no puede ser negativo.");
        if (saldo < 0)
            throw new KardexExcepcionDominio("El saldo resultante no puede ser negativo.");

        return new Kardex
        {
            IdProducto     = idProducto,
            IdAlmacen      = idAlmacen,
            IdProductoLote = idProductoLote,
            FechaHora      = DateTime.Now,
            TipoMovimiento = tipoMovimiento,
            Origen         = origen.ToUpperInvariant(),
            IdOrigen       = idOrigen,
            Descripcion    = descripcion?.Trim(),
            Cantidad       = cantidad,
            PrecioCompra   = precioCompra,
            Saldo          = saldo
        };
    }

    // ── Validaciones de dominio ──────────────────────────────────────────
    private static void ValidarTipoMovimiento(char tipo)
    {
        if (tipo != 'E' && tipo != 'S')
            throw new KardexExcepcionDominio("El tipo de movimiento debe ser 'E' (Entrada) o 'S' (Salida).");
    }

    private static void ValidarOrigen(string origen)
    {
        if (!OrigenesValidos.Contains(origen.ToUpperInvariant()))
            throw new KardexExcepcionDominio(
                $"El origen '{origen}' no es válido. Valores permitidos: {string.Join(", ", OrigenesValidos)}.");
    }
}
