using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Descuento_.Web.Aplicacion.DTOs;

namespace NutriNor.Inventario.Descuento_.Web.Aplicacion.Ports;

public interface IDescuentoCasoUso
{
    Task<RespuestaPaginada<DescuentoListadoDTO>> ListarAsync(FiltroPaginado filtro,                   CancellationToken ct = default);
    Task<List<DescuentoListadoDTO>>             ListarVigentesAsync(                                   CancellationToken ct = default);
    Task<DescuentoDetalleDTO>                   ObtenerPorIdAsync(int id,                              CancellationToken ct = default);
    Task<int>                                   RegistrarAsync(RegistrarDescuentoDTO request,           CancellationToken ct = default);
    Task                                        ActualizarAsync(int id, ActualizarDescuentoDTO request, CancellationToken ct = default);
    Task                                        DesactivarAsync(int id,                                 CancellationToken ct = default);
    Task                                        ActivarAsync(int id,                                    CancellationToken ct = default);
}
