using NutriNor.Inventario.Producto_.Web.Dominio.Excepciones;

namespace NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

/// <summary>
/// Entidad principal de Producto. Mapea la tabla "producto" de PostgreSQL.
/// </summary>
public class Producto
{
    public int      Id                    { get; private set; }
    public string   Descripcion           { get; private set; } = default!;
    public short    IdTipoProducto        { get; private set; } = 1;
    public int?     IdCategoria           { get; private set; }
    public int      IdUnidadMedida        { get; private set; }
    /// <summary>Almacén habitual: se propone en las operaciones, no limita dónde hay stock.</summary>
    public int?     IdAlmacen             { get; private set; }
    public string?  CodigoBarra           { get; private set; }
    public string?  CodigoInterno         { get; private set; }
    public string?  IdUnidadSunat         { get; private set; }
    public decimal  PrecioVenta           { get; private set; }
    public decimal  PrecioCompra          { get; private set; }
    public decimal  CostoPromedio         { get; private set; }
    public decimal  PorcentajeGanancia    { get; private set; }
    public decimal  StockMinimo           { get; private set; }
    public decimal? StockMaximo           { get; private set; }
    public short    IdTipoImpuestoVenta   { get; private set; } = 1;
    public bool     AfectoIcbper          { get; private set; }
    public string?  Imagen                { get; private set; }
    public bool     Activo                { get; private set; }
    public DateTime FechaRegistro         { get; private set; }
    public DateTime? FechaEliminacion     { get; private set; }

    // Colecciones de navegación (lazy-load desde includes)
    public ICollection<ProductoLote>           Lotes           { get; private set; } = [];
    public ICollection<StockAlmacen>           Stocks          { get; private set; } = [];
    public ICollection<ProductoPrecioUnidad>   PreciosUnidad   { get; private set; } = [];
    public ICollection<ProductoPrecioAlmacen>  PreciosAlmacen  { get; private set; } = [];
    public ICollection<ProductoComponente>     Componentes     { get; private set; } = [];
    public ICollection<ProductoVarianteValor>  VarianteValores { get; private set; } = [];
    public ICollection<ProductoHistorialPrecio> HistorialPrecios { get; private set; } = [];

    private Producto() { }

    /// <summary>Crea un nuevo producto. La BD asigna id y fecha_registro.</summary>
    public static Producto Registrar(
        string   descripcion,
        short    idTipoProducto,
        int?     idCategoria,
        int      idUnidadMedida,
        string?  codigoBarra,
        string?  codigoInterno,
        string?  idUnidadSunat,
        decimal  precioVenta,
        decimal  precioCompra,
        decimal  porcentajeGanancia,
        decimal  stockMinimo,
        decimal? stockMaximo,
        short    idTipoImpuestoVenta,
        bool     afectoIcbper,
        int?     idAlmacen)
    {
        ValidarDescripcion(descripcion);
        ValidarPrecios(precioVenta, precioCompra);

        return new Producto
        {
            Descripcion         = descripcion.Trim(),
            IdTipoProducto      = idTipoProducto,
            IdCategoria         = idCategoria,
            IdUnidadMedida      = idUnidadMedida,
            CodigoBarra         = codigoBarra?.Trim(),
            CodigoInterno       = codigoInterno?.Trim(),
            IdUnidadSunat       = idUnidadSunat?.Trim().ToUpperInvariant(),
            PrecioVenta         = precioVenta,
            PrecioCompra        = precioCompra,
            CostoPromedio       = precioCompra,
            PorcentajeGanancia  = porcentajeGanancia,
            StockMinimo         = stockMinimo,
            StockMaximo         = stockMaximo,
            IdTipoImpuestoVenta = idTipoImpuestoVenta,
            AfectoIcbper        = afectoIcbper,
            IdAlmacen           = idAlmacen,
            FechaRegistro       = DateTime.Now
        };
    }

    public void Actualizar(
        string   descripcion,
        short    idTipoProducto,
        int?     idCategoria,
        int      idUnidadMedida,
        string?  codigoBarra,
        string?  codigoInterno,
        string?  idUnidadSunat,
        decimal  precioVenta,
        decimal  precioCompra,
        decimal  porcentajeGanancia,
        decimal  stockMinimo,
        decimal? stockMaximo,
        short    idTipoImpuestoVenta,
        bool     afectoIcbper,
        int?     idAlmacen)
    {
        ValidarDescripcion(descripcion);
        ValidarPrecios(precioVenta, precioCompra);

        Descripcion         = descripcion.Trim();
        IdTipoProducto      = idTipoProducto;
        IdCategoria         = idCategoria;
        IdUnidadMedida      = idUnidadMedida;
        CodigoBarra         = codigoBarra?.Trim();
        CodigoInterno       = codigoInterno?.Trim();
        IdUnidadSunat       = idUnidadSunat?.Trim().ToUpperInvariant();
        PrecioVenta         = precioVenta;
        PrecioCompra        = precioCompra;
        PorcentajeGanancia  = porcentajeGanancia;
        StockMinimo         = stockMinimo;
        StockMaximo         = stockMaximo;
        IdTipoImpuestoVenta = idTipoImpuestoVenta;
        AfectoIcbper        = afectoIcbper;
        IdAlmacen           = idAlmacen;
    }

    public void ActualizarCostoPromedio(decimal nuevoCosto)
    {
        if (nuevoCosto < 0)
            throw new ProductoExcepcionDominio("El costo promedio no puede ser negativo.");
        CostoPromedio = nuevoCosto;
    }

    public void ActualizarImagen(string? rutaImagen) => Imagen = rutaImagen;

    public void EliminarLogico()
    {
        FechaEliminacion = DateTime.Now;
    }

    public void Restaurar()
    {
        FechaEliminacion = null;
    }

    // ── Validaciones de dominio ──────────────────────────────────────────
    private static void ValidarDescripcion(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ProductoExcepcionDominio("La descripción del producto no puede estar vacía.");
        if (descripcion.Length > 200)
            throw new ProductoExcepcionDominio("La descripción no puede superar los 200 caracteres.");
    }

    private static void ValidarPrecios(decimal precioVenta, decimal precioCompra)
    {
        if (precioVenta < 0)
            throw new ProductoExcepcionDominio("El precio de venta no puede ser negativo.");
        if (precioCompra < 0)
            throw new ProductoExcepcionDominio("El precio de compra no puede ser negativo.");
    }
}
