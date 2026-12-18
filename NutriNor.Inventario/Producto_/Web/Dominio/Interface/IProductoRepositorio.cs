using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Producto_.Web.Dominio.Interface;

public interface IProductoRepositorio
{
    // ── Producto ─────────────────────────────────────────────────────────
    Task<Producto>                    ObtenerPorIdAsync(int id,                              CancellationToken ct = default);
    Task<RespuestaPaginada<Producto>> ListarAsync(FiltroPaginado filtro,                     CancellationToken ct = default);
    Task<List<Producto>>              ListarActivosAsync(                                    CancellationToken ct = default);
    Task<List<Producto>>              ListarTodosAsync(                                      CancellationToken ct = default);
    Task                              AgregarAsync(Producto producto,                        CancellationToken ct = default);
    Task                              AgregarVariosAsync(List<Producto> productos,           CancellationToken ct = default);
    Task                              ActualizarAsync(Producto producto,                     CancellationToken ct = default);
    Task<bool>                        ExisteCodigoBarraAsync(string codigo, int? excluirId,  CancellationToken ct = default);
    Task<bool>                        ExisteCodigoInternoAsync(string codigo, int? excluirId, CancellationToken ct = default);

    // ── StockAlmacen ─────────────────────────────────────────────────────
    Task<StockAlmacen?>               ObtenerStockAsync(int idProducto, int idAlmacen,       CancellationToken ct = default);
    Task<List<StockAlmacen>>          ListarStocksPorProductoAsync(int idProducto,           CancellationToken ct = default);
    Task                              AgregarStockAsync(StockAlmacen stock,                  CancellationToken ct = default);
    Task                              ActualizarStockAsync(StockAlmacen stock,               CancellationToken ct = default);

    // ── ProductoLote ─────────────────────────────────────────────────────
    Task<List<ProductoLote>>          ListarLotesPorProductoAsync(int idProducto,            CancellationToken ct = default);
    Task<ProductoLote>                ObtenerLoteAsync(int idLote,                           CancellationToken ct = default);
    Task                              AgregarLoteAsync(ProductoLote lote,                    CancellationToken ct = default);
    Task                              ActualizarLoteAsync(ProductoLote lote,                 CancellationToken ct = default);

    // ── ProductoPrecioUnidad ─────────────────────────────────────────────
    Task<List<ProductoPrecioUnidad>>  ListarPreciosUnidadAsync(int idProducto,               CancellationToken ct = default);
    Task<ProductoPrecioUnidad>        ObtenerPrecioUnidadAsync(int id,                       CancellationToken ct = default);
    Task                              AgregarPrecioUnidadAsync(ProductoPrecioUnidad precio,   CancellationToken ct = default);
    Task                              ActualizarPrecioUnidadAsync(ProductoPrecioUnidad precio, CancellationToken ct = default);
    Task                              EliminarPrecioUnidadAsync(int id,                      CancellationToken ct = default);

    // ── ProductoPrecioAlmacen ────────────────────────────────────────────
    Task<List<ProductoPrecioAlmacen>> ListarPreciosAlmacenAsync(int idProducto,              CancellationToken ct = default);
    Task<ProductoPrecioAlmacen>       ObtenerPrecioAlmacenAsync(int id,                      CancellationToken ct = default);
    Task                              AgregarPrecioAlmacenAsync(ProductoPrecioAlmacen precio, CancellationToken ct = default);
    Task                              ActualizarPrecioAlmacenAsync(ProductoPrecioAlmacen precio, CancellationToken ct = default);
    Task                              EliminarPrecioAlmacenAsync(int id,                     CancellationToken ct = default);

    // ── ProductoComponente ───────────────────────────────────────────────
    Task<List<ProductoComponente>>    ListarComponentesAsync(int idProducto,                 CancellationToken ct = default);
    Task<ProductoComponente>          ObtenerComponenteAsync(int id,                         CancellationToken ct = default);
    Task                              AgregarComponenteAsync(ProductoComponente comp,        CancellationToken ct = default);
    Task                              ActualizarComponenteAsync(ProductoComponente comp,     CancellationToken ct = default);
    Task                              EliminarComponenteAsync(int id,                        CancellationToken ct = default);

    // ── ProductoVarianteValor ────────────────────────────────────────────
    Task<List<ProductoVarianteValor>> ListarVarianteValoresAsync(int idProducto,             CancellationToken ct = default);
    Task                              AgregarVarianteValorAsync(ProductoVarianteValor pvv,   CancellationToken ct = default);
    Task                              EliminarVarianteValorAsync(int id,                     CancellationToken ct = default);

    // ── ProductoHistorialPrecio ──────────────────────────────────────────
    Task<List<ProductoHistorialPrecio>> ListarHistorialPrecioAsync(int idProducto,           CancellationToken ct = default);
    Task                                AgregarHistorialPrecioAsync(ProductoHistorialPrecio h, CancellationToken ct = default);
}
