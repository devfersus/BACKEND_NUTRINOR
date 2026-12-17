namespace NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

/// <summary>
/// Asignación de un valor de variante a un producto (tabla producto_variante_valor).
/// </summary>
public class ProductoVarianteValor
{
    public int Id               { get; private set; }
    public int IdProducto       { get; private set; }
    public int IdVarianteValor  { get; private set; }

    private ProductoVarianteValor() { }

    public static ProductoVarianteValor Registrar(int idProducto, int idVarianteValor)
    {
        if (idProducto <= 0)
            throw new ArgumentException("El identificador de producto no es válido.");
        if (idVarianteValor <= 0)
            throw new ArgumentException("El identificador de variante-valor no es válido.");

        return new ProductoVarianteValor { IdProducto = idProducto, IdVarianteValor = idVarianteValor };
    }
}
