using NutriNor.Compartido.Comun;
using NutriNor.Compras.CreditoCompra_.Web.Aplicacion.DTOs;

namespace NutriNor.Compras.CreditoCompra_.Web.Aplicacion.Ports;

public interface ICreditoCompraCasoUso
{
    Task<CreditoCompraDetalleDTO>                    ObtenerPorIdAsync(int id,                                     CancellationToken ct = default);
    Task<RespuestaPaginada<CreditoCompraListadoDTO>> ListarAsync(FiltroPaginado filtro,                             CancellationToken ct = default);
    Task<List<CreditoCompraListadoDTO>>              ListarPorProveedorAsync(int idProveedor,                      CancellationToken ct = default);
    Task<List<CreditoCompraListadoDTO>>              ListarPendientesAsync(                                        CancellationToken ct = default);
    Task<List<CreditoCompraListadoDTO>>              ListarPagadosAsync(                                           CancellationToken ct = default);
    Task<int>                                        RegistrarAsync(RegistrarCreditoCompraDTO request,             CancellationToken ct = default);
    Task                                             ActualizarAsync(int id, ActualizarCreditoCompraDTO request,  CancellationToken ct = default);
    Task PagarLetraAsync(PagarLetraCreditoDTO request, int? idUsuario,                CancellationToken ct = default);
    Task                                             EliminarAsync(int id,                                        CancellationToken ct = default);
}
