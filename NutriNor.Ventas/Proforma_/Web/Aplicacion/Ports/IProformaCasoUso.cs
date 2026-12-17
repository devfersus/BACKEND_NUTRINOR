using NutriNor.Compartido.Comun;
using NutriNor.Ventas.Proforma_.Web.Aplicacion.DTOs;

namespace NutriNor.Ventas.Proforma_.Web.Aplicacion.Ports;

public interface IProformaCasoUso
{
    Task<ProformaDetalleDTO>                    ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<RespuestaPaginada<ProformaListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<ProformaListadoDTO>>              ListarPorClienteAsync(int idCliente, CancellationToken ct = default);
    Task<int>                                   RegistrarAsync(RegistrarProformaDTO request, CancellationToken ct = default);
    Task                                        ActualizarAsync(int id, ActualizarProformaDTO request, CancellationToken ct = default);
    Task                                        ConcretarAsync(int id, int idVenta, CancellationToken ct = default);
    Task                                        EliminarAsync(int id, CancellationToken ct = default);
    /// <summary>Crea una venta (GUARDADA) a partir de la proforma. Devuelve el id de la venta.</summary>
    Task<int>                                   ConvertirEnVentaAsync(int id, int idSerie, int? idAlmacen, int? idUsuario, CancellationToken ct = default);
}
