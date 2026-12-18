namespace NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;

public interface IConversorUnidades
{
    /// <summary>
    /// A cuántas unidades del producto equivale una unidad de medida (1 SACO = 100 KILOS).
    /// Si no hay equivalencia registrada, lanza una excepción con la unidad que corresponde usar.
    /// </summary>
    Task<decimal> FactorAsync(int idProducto, int idUnidadMedida, CancellationToken ct = default);
}
