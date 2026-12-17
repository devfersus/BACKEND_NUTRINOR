namespace NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Parámetros de abastecimiento por producto. Mapea la tabla "producto_abastecimiento".
/// </summary>
public class ProductoAbastecimiento
{
    public int     Id              { get; private set; }
    public int     IdProducto      { get; private set; }
    public decimal PeriodosOptimos { get; private set; } = 2m;

    private ProductoAbastecimiento() { }

    public static ProductoAbastecimiento Registrar(int idProducto, decimal periodosOptimos)
    {
        ValidarPeriodosOptimos(periodosOptimos);
        return new ProductoAbastecimiento
        {
            IdProducto      = idProducto,
            PeriodosOptimos = periodosOptimos
        };
    }

    public void Actualizar(decimal periodosOptimos)
    {
        ValidarPeriodosOptimos(periodosOptimos);
        PeriodosOptimos = periodosOptimos;
    }

    private static void ValidarPeriodosOptimos(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Los períodos óptimos deben ser mayores a cero.", nameof(valor));
    }
}
