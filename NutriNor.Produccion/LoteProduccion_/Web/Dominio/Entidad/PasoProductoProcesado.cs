using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Excepciones;

namespace NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

/// <summary>
/// Entidad PasoProductoProcesado. Mapea la tabla "paso_producto_procesado" de PostgreSQL.
/// Representa un producto resultante (salida) de un paso de producción.
/// </summary>
public class PasoProductoProcesado
{
    public int  IdPasoProductoProcesado { get; private set; }
    public int  IdPasoProduccion        { get; private set; }
    public int  IdProducto              { get; private set; }   // FK cross-módulo
    public int  IdAlmacen              { get; private set; }   // FK cross-módulo
    public int  IdUnidadMedida         { get; private set; }   // FK cross-módulo
    public decimal Cantidad            { get; private set; }
    public int? IdProductoLote         { get; private set; }   // FK cross-módulo (opcional)

    // Navegación
    public PasoProduccion? PasoProduccionNav { get; private set; }

    private PasoProductoProcesado() { }

    /// <summary>Crea un nuevo producto procesado resultado de un paso de producción.</summary>
    public static PasoProductoProcesado Registrar(
        int  idPasoProduccion,
        int  idProducto,
        int  idAlmacen,
        int  idUnidadMedida,
        decimal cantidad,
        int? idProductoLote)
    {
        ValidarCantidad(cantidad);

        return new PasoProductoProcesado
        {
            IdPasoProduccion = idPasoProduccion,
            IdProducto       = idProducto,
            IdAlmacen        = idAlmacen,
            IdUnidadMedida   = idUnidadMedida,
            Cantidad         = cantidad,
            IdProductoLote   = idProductoLote
        };
    }

    public void Actualizar(
        int  idProducto,
        int  idAlmacen,
        int  idUnidadMedida,
        decimal cantidad,
        int? idProductoLote)
    {
        ValidarCantidad(cantidad);

        IdProducto     = idProducto;
        IdAlmacen      = idAlmacen;
        IdUnidadMedida = idUnidadMedida;
        Cantidad       = cantidad;
        IdProductoLote = idProductoLote;
    }

    // ── Validaciones de dominio ──────────────────────────────────────────
    private static void ValidarCantidad(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new LoteProduccionExcepcionDominio("La cantidad del producto procesado debe ser mayor a cero.");
    }
}
