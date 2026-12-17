namespace NutriNor.Inventario.Descuento_.Web.Dominio.Entidad;

/// <summary>Vinculación entre un descuento y una categoría. Mapea "descuento_categoria".</summary>
public class DescuentoCategoria
{
    public int Id           { get; private set; }
    public int IdDescuento  { get; private set; }
    public int IdCategoria  { get; private set; }

    // Navegación
    public Descuento? DescuentoNav { get; private set; }

    private DescuentoCategoria() { }

    public static DescuentoCategoria Crear(int idDescuento, int idCategoria) =>
        new() { IdDescuento = idDescuento, IdCategoria = idCategoria };
}
