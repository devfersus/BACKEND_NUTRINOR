using NutriNor.Compartido.Comun;
using NutriNor.Ventas.Venta_.Web.Aplicacion.DTOs;

namespace NutriNor.Ventas.Venta_.Web.Aplicacion.Ports;

public interface IVentaCasoUso
{
    Task<VentaDetalleDTO>                    ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<RespuestaPaginada<VentaListadoDTO>> ListarAsync(FiltroVentaDTO filtro, CancellationToken ct = default);
    Task<List<VentaListadoDTO>>              ListarPorClienteAsync(int idCliente, CancellationToken ct = default);
    Task<int>                                RegistrarAsync(RegistrarVentaDTO request, CancellationToken ct = default);
    Task                                     EliminarAsync(int id, CancellationToken ct = default);
    Task                                     AplicarPagoAsync(int id, decimal monto, CancellationToken ct = default);
    /// <summary>Emite la venta: descuenta stock (kardex), genera el comprobante y pasa a PENDIENTE.</summary>
    Task                                     EmitirAsync(int id, int? idUsuario, CancellationToken ct = default);
    /// <summary>Registra un cobro de la venta (movimiento financiero). Devuelve el id del movimiento.</summary>
    Task<int>                                RegistrarCobroAsync(int id, RegistrarCobroVentaDTO request, int? idUsuario, CancellationToken ct = default);

    // Orden de Despacho
    Task<int>                    RegistrarOrdenDespachoAsync(RegistrarOrdenDespachoDTO request, CancellationToken ct = default);
    Task<OrdenDespachoDTO>       ObtenerOrdenDespachoAsync(int id, CancellationToken ct = default);
    Task<List<OrdenDespachoDTO>> ListarOrdenesDespachoAsync(int? idVenta, string? estado, CancellationToken ct = default);
    Task                         DespacharOrdenAsync(int id, CancellationToken ct = default);
    Task                         AnularOrdenDespachoAsync(int id, CancellationToken ct = default);

    // Pago Nota de Crédito
    Task<int>                       RegistrarPagoNotaCreditoAsync(RegistrarPagoNotaCreditoDTO request, CancellationToken ct = default);
    Task<List<PagoNotaCreditoDTO>>  ListarPagosNotaCreditoAsync(int idVenta, CancellationToken ct = default);
}
