using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.DTOs;
using NutriNor.Compartido.Comun;

namespace NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;

public interface IMovimientoInventarioCasoUso
{
    Task<MovimientoInventarioDetalleDTO>              ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<RespuestaPaginada<MovimientoInventarioListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<MovimientoInventarioListadoDTO>>        ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default);
    Task<int>                                         RegistrarAsync(RegistrarMovimientoInventarioDTO request, CancellationToken ct = default);
    Task                                              ActualizarAsync(int id, ActualizarMovimientoInventarioDTO request, CancellationToken ct = default);
    Task                                              AplicarAsync(int id, CancellationToken ct = default);
    Task                                              AnularAsync(int id, CancellationToken ct = default);
}
