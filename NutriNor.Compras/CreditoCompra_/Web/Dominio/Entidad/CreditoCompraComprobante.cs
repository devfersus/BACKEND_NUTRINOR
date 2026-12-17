namespace NutriNor.Compras.CreditoCompra_.Web.Dominio.Entidad;

/// <summary>
/// Vinculación entre un crédito y los comprobantes de compra que lo originan.
/// Mapea la tabla "credito_compra_comprobante".
/// </summary>
public class CreditoCompraComprobante
{
    public int Id              { get; private set; }
    public int IdCreditoCompra { get; private set; }
    public int IdCompra        { get; private set; }

    // Navegación
    public CreditoCompra? CreditoCompraNav { get; private set; }

    private CreditoCompraComprobante() { }

    public static CreditoCompraComprobante Crear(int idCreditoCompra, int idCompra) =>
        new() { IdCreditoCompra = idCreditoCompra, IdCompra = idCompra };
}
