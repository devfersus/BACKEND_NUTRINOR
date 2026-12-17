using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Bonificacion_.Web.Aplicacion.DTOs;

namespace NutriNor.Inventario.Bonificacion_.Web.Aplicacion.Ports;

public interface IBonificacionCasoUso
{
    Task<RespuestaPaginada<BonificacionListadoDTO>> ListarAsync(FiltroPaginado filtro,                    CancellationToken ct = default);
    Task<List<BonificacionListadoDTO>>             ListarVigentesAsync(                                   CancellationToken ct = default);
    Task<List<BonificacionDetalleDTO>>             ListarVigentesPorProductoAsync(int idProducto,          CancellationToken ct = default);
    Task<BonificacionDetalleDTO>                   ObtenerPorIdAsync(int id,                              CancellationToken ct = default);
    Task<int>                                      RegistrarAsync(RegistrarBonificacionDTO request,        CancellationToken ct = default);
    Task                                           ActualizarAsync(int id, ActualizarBonificacionDTO req, CancellationToken ct = default);
    Task                                           DesactivarAsync(int id,                                 CancellationToken ct = default);
    Task                                           ActivarAsync(int id,                                    CancellationToken ct = default);
}
