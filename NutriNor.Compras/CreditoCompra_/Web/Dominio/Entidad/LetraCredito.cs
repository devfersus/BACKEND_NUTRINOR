namespace NutriNor.Compras.CreditoCompra_.Web.Dominio.Entidad;

/// <summary>
/// Letra/cuota de un crédito de compra. Mapea la tabla "letra_credito".
/// </summary>
public class LetraCredito
{
    public int      Id                   { get; private set; }
    public int      IdCreditoCompra      { get; private set; }
    public short    NumeroLetra          { get; private set; }
    public string?  DocumentoReferencia  { get; private set; }
    public DateOnly FechaEmision         { get; private set; }
    public DateOnly FechaLimite          { get; private set; }
    public decimal  Importe              { get; private set; }
    public decimal  MontoPagado          { get; private set; }
    public string   Estado               { get; private set; } = "PENDIENTE";

    // Navegación
    public CreditoCompra? CreditoCompraNav { get; private set; }

    private LetraCredito() { }

    public static LetraCredito Crear(
        int      idCreditoCompra,
        short    numeroLetra,
        string?  documentoReferencia,
        DateOnly fechaEmision,
        DateOnly fechaLimite,
        decimal  importe)
    {
        if (importe <= 0)
            throw new ArgumentException("El importe de la letra debe ser mayor a cero.", nameof(importe));
        if (fechaLimite < fechaEmision)
            throw new ArgumentException("La fecha límite no puede ser anterior a la fecha de emisión.", nameof(fechaLimite));

        return new LetraCredito
        {
            IdCreditoCompra     = idCreditoCompra,
            NumeroLetra         = numeroLetra,
            DocumentoReferencia = documentoReferencia?.Trim(),
            FechaEmision        = fechaEmision,
            FechaLimite         = fechaLimite,
            Importe             = importe,
            MontoPagado         = 0m,
            Estado              = "PENDIENTE"
        };
    }

    public void AplicarPago(decimal montoPagado)
    {
        if (montoPagado < 0)
            throw new ArgumentException("El monto pagado no puede ser negativo.", nameof(montoPagado));
        MontoPagado = montoPagado;
        if (MontoPagado >= Importe)
            Estado = "PAGADO";
    }

    public void ActualizarDocumentoReferencia(string? documento) =>
        DocumentoReferencia = documento?.Trim();
}
