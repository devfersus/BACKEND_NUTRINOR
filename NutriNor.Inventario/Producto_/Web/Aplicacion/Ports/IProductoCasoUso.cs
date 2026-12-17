using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;

namespace NutriNor.Inventario.Producto_.Web.Aplicacion.Ports;

public interface IProductoCasoUso
{
    // ── Producto ─────────────────────────────────────────────────────────
    Task<ProductoDetalleDTO>              ObtenerPorIdAsync(int id,                              CancellationToken ct = default);
    Task<RespuestaPaginada<ProductoListadoDTO>> ListarAsync(FiltroPaginado filtro,               CancellationToken ct = default);
    Task<List<ProductoListadoDTO>>        ListarActivosAsync(                                    CancellationToken ct = default);
    Task<int>                             RegistrarAsync(RegistrarProductoDTO request,            CancellationToken ct = default);
    Task                                  ActualizarAsync(int id, ActualizarProductoDTO request, CancellationToken ct = default);
    Task                                  EliminarAsync(int id,                                  CancellationToken ct = default);
    Task                                  RestaurarAsync(int id,                                 CancellationToken ct = default);
    Task                                  ActualizarImagenAsync(int id, string? rutaImagen,      CancellationToken ct = default);

    // ── Stock ────────────────────────────────────────────────────────────
    Task<List<StockAlmacenDTO>>           ListarStocksPorProductoAsync(int idProducto,           CancellationToken ct = default);
    Task                                  AjustarStockAsync(int idProducto, int idAlmacen, decimal nuevoStock, CancellationToken ct = default);

    // ── Lotes ────────────────────────────────────────────────────────────
    Task<List<ProductoLoteDTO>>           ListarLotesAsync(int idProducto,                       CancellationToken ct = default);
    Task<int>                             RegistrarLoteAsync(RegistrarProductoLoteDTO r,          CancellationToken ct = default);
    Task                                  ActualizarLoteAsync(int id, ActualizarProductoLoteDTO r, CancellationToken ct = default);

    // ── Precios por unidad ───────────────────────────────────────────────
    Task<List<ProductoPrecioUnidadDTO>>   ListarPreciosUnidadAsync(int idProducto,               CancellationToken ct = default);
    Task<int>                             RegistrarPrecioUnidadAsync(RegistrarPrecioUnidadDTO r,  CancellationToken ct = default);
    Task                                  ActualizarPrecioUnidadAsync(int id, ActualizarPrecioUnidadDTO r, CancellationToken ct = default);
    Task                                  EliminarPrecioUnidadAsync(int id,                      CancellationToken ct = default);

    // ── Precios por almacén ──────────────────────────────────────────────
    Task<List<ProductoPrecioAlmacenDTO>>  ListarPreciosAlmacenAsync(int idProducto,              CancellationToken ct = default);
    Task<int>                             RegistrarPrecioAlmacenAsync(RegistrarPrecioAlmacenDTO r, CancellationToken ct = default);
    Task                                  ActualizarPrecioAlmacenAsync(int id, ActualizarPrecioAlmacenDTO r, CancellationToken ct = default);
    Task                                  EliminarPrecioAlmacenAsync(int id,                     CancellationToken ct = default);

    // ── Componentes ──────────────────────────────────────────────────────
    Task<List<ProductoComponenteDTO>>     ListarComponentesAsync(int idProducto,                 CancellationToken ct = default);
    Task<int>                             RegistrarComponenteAsync(RegistrarComponenteDTO r,      CancellationToken ct = default);
    Task                                  ActualizarComponenteAsync(int id, ActualizarComponenteDTO r, CancellationToken ct = default);
    Task                                  EliminarComponenteAsync(int id,                        CancellationToken ct = default);

    // ── Variantes ────────────────────────────────────────────────────────
    Task<List<ProductoVarianteValorDTO>>  ListarVarianteValoresAsync(int idProducto,             CancellationToken ct = default);
    Task<int>                             AsignarVarianteValorAsync(AsignarVarianteValorDTO r,    CancellationToken ct = default);
    Task                                  EliminarVarianteValorAsync(int id,                     CancellationToken ct = default);

    // ── Historial de precios ─────────────────────────────────────────────
    Task<List<ProductoHistorialPrecioDTO>> ListarHistorialPrecioAsync(int idProducto,            CancellationToken ct = default);
}
