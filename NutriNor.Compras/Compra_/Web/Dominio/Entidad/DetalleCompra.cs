namespace NutriNor.Compras.Compra_.Web.Dominio.Entidad;

/// <summary>
/// Línea de detalle de una compra. Mapea la tabla "detalle_compra".
/// </summary>
public class DetalleCompra
{
    public int      Id                   { get; private set; }
    public int      IdCompra             { get; private set; }
    public short    NumeroItem           { get; private set; } = 1;
    public int      IdProducto           { get; private set; }
    public int      IdUnidadMedida       { get; private set; }
    public decimal  Cantidad             { get; private set; }
    public decimal  CantidadBase         { get; private set; }
    public decimal  Importe              { get; private set; }
    public string   TipoIgv              { get; private set; } = "SIN_IGV";
    public decimal  ValorCompra          { get; private set; }
    public decimal  Impuesto             { get; private set; }
    public decimal  PrecioUnitario       { get; private set; }
    public decimal  Gasto                { get; private set; }
    public decimal  CostoUnitario        { get; private set; }
    public bool     EsRegalo             { get; private set; }
    public string?  CodigoLote           { get; private set; }
    public DateOnly? FechaVencimiento    { get; private set; }
    public int?     IdProductoLote       { get; private set; }
    public decimal? PrecioVenta          { get; private set; }
    public decimal? PorcentajeIncremento { get; private set; }

    // Navegación
    public Compra?                               CompraNav        { get; private set; }
    public ICollection<DetalleCompraPrecioUnidad> PreciosUnidad   { get; private set; } = [];

    private DetalleCompra() { }

    public static DetalleCompra Crear(
        int      idCompra,
        short    numeroItem,
        int      idProducto,
        int      idUnidadMedida,
        decimal  cantidad,
        decimal  cantidadBase,
        decimal  importe,
        string   tipoIgv,
        decimal  valorCompra,
        decimal  impuesto,
        decimal  precioUnitario,
        decimal  gasto,
        decimal  costoUnitario,
        bool     esRegalo,
        string?  codigoLote,
        DateOnly? fechaVencimiento,
        int?     idProductoLote,
        decimal? precioVenta,
        decimal? porcentajeIncremento)
    {
        ValidarTipoIgv(tipoIgv);
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero.", nameof(cantidad));
        if (importe < 0)
            throw new ArgumentException("El importe no puede ser negativo.", nameof(importe));
        if (precioVenta.HasValue && precioVenta < 0)
            throw new ArgumentException("El precio de venta no puede ser negativo.", nameof(precioVenta));

        return new DetalleCompra
        {
            IdCompra              = idCompra,
            NumeroItem            = numeroItem,
            IdProducto            = idProducto,
            IdUnidadMedida        = idUnidadMedida,
            Cantidad              = cantidad,
            CantidadBase          = cantidadBase,
            Importe               = importe,
            TipoIgv               = tipoIgv,
            ValorCompra           = valorCompra,
            Impuesto              = impuesto,
            PrecioUnitario        = precioUnitario,
            Gasto                 = gasto,
            CostoUnitario         = costoUnitario,
            EsRegalo              = esRegalo,
            CodigoLote            = codigoLote?.Trim(),
            FechaVencimiento      = fechaVencimiento,
            IdProductoLote        = idProductoLote,
            PrecioVenta           = precioVenta,
            PorcentajeIncremento  = porcentajeIncremento
        };
    }

    public void Actualizar(
        short    numeroItem,
        int      idProducto,
        int      idUnidadMedida,
        decimal  cantidad,
        decimal  cantidadBase,
        decimal  importe,
        string   tipoIgv,
        decimal  valorCompra,
        decimal  impuesto,
        decimal  precioUnitario,
        decimal  gasto,
        decimal  costoUnitario,
        bool     esRegalo,
        string?  codigoLote,
        DateOnly? fechaVencimiento,
        int?     idProductoLote,
        decimal? precioVenta,
        decimal? porcentajeIncremento)
    {
        ValidarTipoIgv(tipoIgv);
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero.", nameof(cantidad));
        if (importe < 0)
            throw new ArgumentException("El importe no puede ser negativo.", nameof(importe));
        if (precioVenta.HasValue && precioVenta < 0)
            throw new ArgumentException("El precio de venta no puede ser negativo.", nameof(precioVenta));

        NumeroItem           = numeroItem;
        IdProducto           = idProducto;
        IdUnidadMedida       = idUnidadMedida;
        Cantidad             = cantidad;
        CantidadBase         = cantidadBase;
        Importe              = importe;
        TipoIgv              = tipoIgv;
        ValorCompra          = valorCompra;
        Impuesto             = impuesto;
        PrecioUnitario       = precioUnitario;
        Gasto                = gasto;
        CostoUnitario        = costoUnitario;
        EsRegalo             = esRegalo;
        CodigoLote           = codigoLote?.Trim();
        FechaVencimiento     = fechaVencimiento;
        IdProductoLote       = idProductoLote;
        PrecioVenta          = precioVenta;
        PorcentajeIncremento = porcentajeIncremento;
    }

    private static void ValidarTipoIgv(string tipoIgv)
    {
        string[] validos = ["SIN_IGV", "ADICIONAL", "INCLUIDO"];
        if (!validos.Contains(tipoIgv))
            throw new ArgumentException($"TipoIgv inválido. Valores permitidos: {string.Join(", ", validos)}.", nameof(tipoIgv));
    }
}
