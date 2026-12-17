namespace NutriNor.Inventario.Descuento_.Web.Dominio.Entidad;

/// <summary>Vinculación entre un descuento y un producto específico. Mapea "descuento_producto".</summary>
public class DescuentoProducto
{
    public int Id           { get; private set; }
    public int IdDescuento  { get; private set; }
    public int IdProducto   { get; private set; }

    // Navegación
    public Descuento? DescuentoNav { get; private set; }

    private DescuentoProducto() { }

    public static DescuentoProducto Crear(int idDescuento, int idProducto) =>
        new() { IdDescuento = idDescuento, IdProducto = idProducto };
}
