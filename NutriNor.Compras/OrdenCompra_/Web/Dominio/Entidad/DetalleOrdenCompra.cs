namespace NutriNor.Compras.OrdenCompra_.Web.Dominio.Entidad;

/// <summary>
/// Línea de detalle de una orden de compra. Mapea la tabla "detalle_orden_compra".
/// </summary>
public class DetalleOrdenCompra
{
    public int      Id               { get; private set; }
    public int      IdOrdenCompra    { get; private set; }
    public short    NumeroItem       { get; private set; } = 1;
    public int      IdProducto       { get; private set; }
    public int      IdUnidadMedida   { get; private set; }
    public decimal  Cantidad         { get; private set; }
    public decimal  Importe          { get; private set; }
    public string   TipoIgv          { get; private set; } = "SIN_IGV";
    public decimal  ValorCompra      { get; private set; }
    public decimal  Impuesto         { get; private set; }
    public decimal  PrecioUnitario   { get; private set; }
    public DateOnly? FechaVencimiento { get; private set; }
    public string?  CodigoLote       { get; private set; }

    // Navegación
    public OrdenCompra? OrdenCompraNav { get; private set; }

    private DetalleOrdenCompra() { }

    public static DetalleOrdenCompra Crear(
        int      idOrdenCompra,
        short    numeroItem,
        int      idProducto,
        int      idUnidadMedida,
        decimal  cantidad,
        decimal  importe,
        string   tipoIgv,
        decimal  valorCompra,
        decimal  impuesto,
        decimal  precioUnitario,
        DateOnly? fechaVencimiento,
        string?  codigoLote)
    {
        ValidarTipoIgv(tipoIgv);
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero.", nameof(cantidad));
        if (importe < 0)
            throw new ArgumentException("El importe no puede ser negativo.", nameof(importe));

        return new DetalleOrdenCompra
        {
            IdOrdenCompra    = idOrdenCompra,
            NumeroItem       = numeroItem,
            IdProducto       = idProducto,
            IdUnidadMedida   = idUnidadMedida,
            Cantidad         = cantidad,
            Importe          = importe,
            TipoIgv          = tipoIgv,
            ValorCompra      = valorCompra,
            Impuesto         = impuesto,
            PrecioUnitario   = precioUnitario,
            FechaVencimiento = fechaVencimiento,
            CodigoLote       = codigoLote?.Trim()
        };
    }

    public void Actualizar(
        short    numeroItem,
        int      idProducto,
        int      idUnidadMedida,
        decimal  cantidad,
        decimal  importe,
        string   tipoIgv,
        decimal  valorCompra,
        decimal  impuesto,
        decimal  precioUnitario,
        DateOnly? fechaVencimiento,
        string?  codigoLote)
    {
        ValidarTipoIgv(tipoIgv);
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero.", nameof(cantidad));
        if (importe < 0)
            throw new ArgumentException("El importe no puede ser negativo.", nameof(importe));

        NumeroItem       = numeroItem;
        IdProducto       = idProducto;
        IdUnidadMedida   = idUnidadMedida;
        Cantidad         = cantidad;
        Importe          = importe;
        TipoIgv          = tipoIgv;
        ValorCompra      = valorCompra;
        Impuesto         = impuesto;
        PrecioUnitario   = precioUnitario;
        FechaVencimiento = fechaVencimiento;
        CodigoLote       = codigoLote?.Trim();
    }

    private static void ValidarTipoIgv(string tipoIgv)
    {
        string[] validos = ["SIN_IGV", "ADICIONAL", "INCLUIDO"];
        if (!validos.Contains(tipoIgv))
            throw new ArgumentException($"TipoIgv inválido. Valores permitidos: {string.Join(", ", validos)}.", nameof(tipoIgv));
    }
}
