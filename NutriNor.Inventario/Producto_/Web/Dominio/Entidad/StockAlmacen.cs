namespace NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

/// <summary>
/// Stock de un producto en un almacén (tabla stock_almacen).
/// </summary>
public class StockAlmacen
{
    public int     Id         { get; private set; }
    public int     IdProducto { get; private set; }
    public int     IdAlmacen  { get; private set; }
    public decimal Stock      { get; private set; }

    private StockAlmacen() { }

    public static StockAlmacen Registrar(int idProducto, int idAlmacen, decimal stockInicial = 0)
    {
        return new StockAlmacen
        {
            IdProducto = idProducto,
            IdAlmacen  = idAlmacen,
            Stock      = stockInicial
        };
    }

    public void AjustarStock(decimal nuevoStock) => Stock = nuevoStock;

    public void Incrementar(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad a incrementar debe ser mayor que cero.");
        Stock += cantidad;
    }

    public void Decrementar(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad a decrementar debe ser mayor que cero.");
        if (Stock - cantidad < 0)
            throw new InvalidOperationException("El stock resultante no puede ser negativo.");
        Stock -= cantidad;
    }
}
