using NutriNor.Compartido.Comun;
using NutriNor.Compras.Compra_.Web.Aplicacion.DTOs;

namespace NutriNor.Compras.Compra_.Web.Aplicacion.Ports;

public interface ICompraCasoUso
{
    Task<CompraDetalleDTO>                    ObtenerPorIdAsync(int id,                                CancellationToken ct = default);
    Task<RespuestaPaginada<CompraListadoDTO>> ListarAsync(FiltroPaginado filtro,                        CancellationToken ct = default);
    Task<List<CompraListadoDTO>>              ListarPorProveedorAsync(int idProveedor,                 CancellationToken ct = default);
    Task<int>                                 RegistrarAsync(RegistrarCompraDTO request,               CancellationToken ct = default);
    Task                                      ActualizarAsync(int id, ActualizarCompraDTO request,    CancellationToken ct = default);
    Task                                      CambiarEstadoAsync(int id, string nuevoEstado,          CancellationToken ct = default);
    Task                                      VerificarAsync(int id,                                   CancellationToken ct = default);
    Task                                      AplicarStockAsync(int id,                               CancellationToken ct = default);
    Task                                      RegistrarPagoAsync(RegistrarPagoCompraDTO request,      CancellationToken ct = default);
    Task                                      EliminarAsync(int id,                                   CancellationToken ct = default);
    /// <summary>Registra la compra: ingresa stock (kardex), actualiza precios y, si es al contado, registra el pago.</summary>
    Task      ConfirmarAsync(int id, ConfirmarCompraDTO request, int? idUsuario, CancellationToken ct = default);
    /// <summary>Registra un pago a la compra (movimiento financiero de egreso). Devuelve el id del movimiento.</summary>
    Task<int> PagarAsync(int id, PagarCompraDTO request, int? idUsuario, CancellationToken ct = default);
}
