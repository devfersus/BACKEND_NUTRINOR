using NutriNor.Inventario.Producto_.Web.Dominio.Excepciones;

namespace NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

/// <summary>
/// Componente de un producto combo/kit (tabla producto_componente).
/// id_producto != id_componente está garantizado por CHECK en BD.
/// </summary>
public class ProductoComponente
{
    public int     Id           { get; private set; }
    public int     IdProducto   { get; private set; }
    public int     IdComponente { get; private set; }
    public decimal Cantidad     { get; private set; }

    private ProductoComponente() { }

    public static ProductoComponente Registrar(int idProducto, int idComponente, decimal cantidad)
    {
        if (idProducto == idComponente)
            throw new ProductoExcepcionDominio("Un producto no puede ser componente de sí mismo.");
        if (cantidad <= 0)
            throw new ProductoExcepcionDominio("La cantidad del componente debe ser mayor que cero.");

        return new ProductoComponente
        {
            IdProducto   = idProducto,
            IdComponente = idComponente,
            Cantidad     = cantidad
        };
    }

    public void ActualizarCantidad(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ProductoExcepcionDominio("La cantidad del componente debe ser mayor que cero.");
        Cantidad = cantidad;
    }
}
