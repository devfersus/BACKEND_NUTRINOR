using System.Globalization;
using NutriNor.Compartido.Comun;
using static NutriNor.Compartido.Importacion.LectorCeldas;

namespace NutriNor.Almacen.Importacion_.Web.Aplicacion.CasosUso;

internal sealed record ProductoItem(int IdProducto, string? CodigoInterno, string? CodigoBarras, string Descripcion, int IdUnidadMedida, bool Activo);
internal sealed record UnidadItem(int IdUnidadMedida, string Descripcion, string Prefijo, int? IdUnidadPadre, decimal Cantidad, bool Activo);
internal sealed record AlmacenItem(int IdAlmacen, string Nombre);
internal sealed record EquivalenciaItem(int IdProducto, int IdUnidadMedida, decimal Cantidad);
internal sealed record StockProductoItem(int IdProducto, int IdAlmacen, decimal Cantidad);

/// <summary>
/// Productos, unidades, almacenes y stock del sistema, para ubicar lo que el usuario nombra en las celdas.
/// Se lee por SQL porque este módulo no depende de Inventario.
/// </summary>
internal sealed class CatalogoAlmacen
{
    private List<ProductoItem> _productos = [];
    private List<UnidadItem> _unidades = [];
    private List<AlmacenItem> _almacenes = [];
    private Dictionary<(int, int), decimal> _equivalencias = [];
    private Dictionary<(int, int), decimal> _stock = [];

    public static async Task<CatalogoAlmacen> LeerAsync(IFuncionesBd bd, CancellationToken ct) => new()
    {
        _productos = await bd.ListaAsync<ProductoItem>($"SELECT id_producto, codigo_interno, codigo_barras, descripcion, id_unidad_medida, (fecha_eliminacion IS NULL) AS activo FROM producto", ct),
        _unidades  = await bd.ListaAsync<UnidadItem>($"SELECT id_unidad_medida, descripcion, prefijo, id_unidad_padre, cantidad, activo FROM unidad_medida", ct),
        _almacenes = await bd.ListaAsync<AlmacenItem>($"SELECT id_almacen, nombre FROM almacen WHERE activo", ct),
        _equivalencias = (await bd.ListaAsync<EquivalenciaItem>($"SELECT id_producto, id_unidad_medida, cantidad FROM producto_precio_unidad WHERE id_almacen IS NULL", ct))
            .ToDictionary(e => (e.IdProducto, e.IdUnidadMedida), e => e.Cantidad),
        _stock = (await bd.ListaAsync<StockProductoItem>($"SELECT id_producto, id_almacen, cantidad FROM stock_almacen", ct))
            .ToDictionary(s => (s.IdProducto, s.IdAlmacen), s => s.Cantidad),
    };

    public decimal Stock(int idProducto, int idAlmacen) => _stock.GetValueOrDefault((idProducto, idAlmacen));

    public string NombreAlmacen(int? id) => _almacenes.FirstOrDefault(a => a.IdAlmacen == id)?.Nombre ?? "";

    /// <param name="cual">"almacén de origen", "almacén de destino" o "almacén".</param>
    public int? Almacen(string? celda, string cual, bool obligatorio, List<string> errores)
    {
        var nombre = Limpiar(celda);
        if (nombre is null)
        {
            if (obligatorio) errores.Add($"Falta el {cual}");
            return null;
        }
        var almacen = _almacenes.FirstOrDefault(a => Igual(a.Nombre, nombre));
        if (almacen is null) errores.Add($"No existe el almacén {nombre}");
        return almacen?.IdAlmacen;
    }

    /// <summary>
    /// Busca por código interno, código de barras o descripción. Con `idAlmacen` también sirven los productos
    /// inactivos que todavía tienen stock ahí: la toma los incluye y no se puede cerrar sin contarlos.
    /// </summary>
    public ProductoItem? Producto(string? celda, List<string> errores, int? idAlmacen = null)
    {
        var texto = Limpiar(celda);
        if (texto is null) { errores.Add("Falta el producto"); return null; }

        var hallados = _productos.Where(p => Igual(p.CodigoInterno, texto) || Igual(p.CodigoBarras, texto) || Igual(p.Descripcion, texto)).ToList();
        var validos  = hallados.Where(p => p.Activo).ToList();
        if (validos.Count == 0 && idAlmacen is not null)
            validos = hallados.Where(p => Stock(p.IdProducto, idAlmacen.Value) != 0).ToList();

        if (validos.Count == 1) return validos[0];
        errores.Add(validos.Count > 1
            ? $"{texto} coincide con varios productos: {string.Join(", ", validos.Select(p => p.Descripcion))}"
            : hallados.Count > 0 ? $"El producto {texto} está inactivo" : $"No existe el producto {texto}");
        return null;
    }

    /// <summary>
    /// Unidad escrita (o la del producto si está vacía) y a cuántas unidades del producto equivale.
    /// Mismo criterio que fn_factor_unidad, pero sin equivalencia registrada es error en vez de asumir 1.
    /// </summary>
    public (UnidadItem Unidad, decimal Factor)? Unidad(string? celda, ProductoItem producto, List<string> errores)
    {
        var propia  = UnidadDe(producto);
        var buscada = Limpiar(celda);
        if (buscada is null) return (propia, 1);

        var activas  = _unidades.Where(u => u.Activo).ToList();
        var halladas = activas.Where(u => Igual(Nombre(u), buscada)).ToList();
        if (halladas.Count == 0) halladas = activas.Where(u => Igual(u.Descripcion, buscada)).ToList();
        if (halladas.Count == 0) halladas = activas.Where(u => Igual(u.Prefijo, buscada)).ToList();
        if (halladas.Count != 1)
        {
            errores.Add(halladas.Count == 0
                ? $"No existe la unidad {buscada}"
                : $"Hay varias unidades {buscada}: escriba {string.Join(" o ", halladas.Select(Nombre))}");
            return null;
        }

        var unidad = halladas[0];
        if (unidad.IdUnidadMedida == propia.IdUnidadMedida) return (unidad, 1);
        if (unidad.IdUnidadPadre == propia.IdUnidadMedida) return (unidad, unidad.Cantidad);
        if (_equivalencias.TryGetValue((producto.IdProducto, unidad.IdUnidadMedida), out var factor)) return (unidad, factor);
        errores.Add($"El producto se maneja en {Nombre(propia)} y no hay equivalencia con {Nombre(unidad)}");
        return null;
    }

    public UnidadItem UnidadDe(ProductoItem p) => _unidades.First(u => u.IdUnidadMedida == p.IdUnidadMedida);

    private static string Nombre(UnidadItem u) => $"{u.Descripcion} ({u.Prefijo})";

    public static string Numero(decimal n) => n.ToString("#,##0.####", CultureInfo.InvariantCulture);

    /// <summary>"2 CAJA = 200 UNIDAD", o solo "5 KILOS" si ya está en la unidad del producto.</summary>
    public string Cantidad(decimal cantidad, UnidadItem unidad, decimal factor, ProductoItem producto) =>
        $"{Numero(cantidad)} {unidad.Descripcion}" +
        (unidad.IdUnidadMedida == producto.IdUnidadMedida ? "" : $" = {Numero(cantidad * factor)} {UnidadDe(producto).Descripcion}");
}
