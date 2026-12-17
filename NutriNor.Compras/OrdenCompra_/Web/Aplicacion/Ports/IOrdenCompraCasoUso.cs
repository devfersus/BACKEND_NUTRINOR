using NutriNor.Compartido.Comun;
using NutriNor.Compras.OrdenCompra_.Web.Aplicacion.DTOs;

namespace NutriNor.Compras.OrdenCompra_.Web.Aplicacion.Ports;

public interface IOrdenCompraCasoUso
{
    Task<OrdenCompraDetalleDTO>                    ObtenerPorIdAsync(int id,                                  CancellationToken ct = default);
    Task<RespuestaPaginada<OrdenCompraListadoDTO>> ListarAsync(FiltroPaginado filtro,                          CancellationToken ct = default);
    Task<List<OrdenCompraListadoDTO>>              ListarPendientesAsync(int? idProveedor,                    CancellationToken ct = default);
    Task<int>                                      RegistrarAsync(RegistrarOrdenCompraDTO request,            CancellationToken ct = default);
    Task                                           ActualizarAsync(int id, ActualizarOrdenCompraDTO request, CancellationToken ct = default);
    Task                                           EliminarAsync(int id,                                     CancellationToken ct = default);
}
