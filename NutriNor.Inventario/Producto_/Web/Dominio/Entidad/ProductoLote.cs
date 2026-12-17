using NutriNor.Inventario.Producto_.Web.Dominio.Excepciones;

namespace NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

/// <summary>
/// Lote de producto en almacén (tabla producto_lote).
/// </summary>
public class ProductoLote
{
    public int       Id               { get; private set; }
    public int       IdProducto       { get; private set; }
    public int       IdAlmacen        { get; private set; }
    public string    CodigoLote       { get; private set; } = default!;
    public DateOnly? FechaVencimiento { get; private set; }
    public decimal   Cantidad         { get; private set; }
    public bool      Activo           { get; private set; } = true;

    private ProductoLote() { }

    public static ProductoLote Registrar(
        int      idProducto,
        int      idAlmacen,
        string   codigoLote,
        DateOnly? fechaVencimiento,
        decimal  cantidad)
    {
        if (string.IsNullOrWhiteSpace(codigoLote))
            throw new ProductoExcepcionDominio("El código del lote no puede estar vacío.");
        if (cantidad < 0)
            throw new ProductoExcepcionDominio("La cantidad del lote no puede ser negativa.");

        return new ProductoLote
        {
            IdProducto       = idProducto,
            IdAlmacen        = idAlmacen,
            CodigoLote       = codigoLote.Trim(),
            FechaVencimiento = fechaVencimiento,
            Cantidad         = cantidad,
            Activo           = true
        };
    }

    public void ActualizarCantidad(decimal cantidad)
    {
        if (cantidad < 0)
            throw new ProductoExcepcionDominio("La cantidad del lote no puede ser negativa.");
        Cantidad = cantidad;
    }

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;
}
