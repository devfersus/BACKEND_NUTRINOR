using NutriNor.Compartido.Comun;
using NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Venta_.Web.Dominio.Interface;

public interface IVentaRepositorio
{
    Task<Venta>                    ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<RespuestaPaginada<Venta>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<Venta>>              ListarPorClienteAsync(int idCliente, CancellationToken ct = default);
    Task<List<Venta>>              ListarPorFechaAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default);
    Task                           AgregarAsync(Venta venta, CancellationToken ct = default);
    Task                           ActualizarAsync(Venta venta, CancellationToken ct = default);

    // Orden de Despacho
    Task<OrdenDespacho>  ObtenerOrdenDespachoAsync(int id, CancellationToken ct = default);
    Task<List<OrdenDespacho>> ListarOrdenesDespachoAsync(int? idVenta, string? estado, CancellationToken ct = default);
    Task                 AgregarOrdenDespachoAsync(OrdenDespacho orden, CancellationToken ct = default);
    Task                 ActualizarOrdenDespachoAsync(OrdenDespacho orden, CancellationToken ct = default);

    // Pago Nota de Crédito
    Task AgregarPagoNotaCreditoAsync(PagoNotaCredito pago, CancellationToken ct = default);
    Task<List<PagoNotaCredito>> ListarPagosNotaCreditoPorVentaAsync(int idVenta, CancellationToken ct = default);
}
