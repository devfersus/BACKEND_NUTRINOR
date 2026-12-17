using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Cliente_.Web.Aplicacion.DTOs;

namespace NutriNor.Contactos.Cliente_.Web.Aplicacion.Ports;

public interface IClienteCasoUso
{
    Task<ClienteDetalleDTO>                  ObtenerPorIdAsync(int id,                              CancellationToken ct = default);
    Task<RespuestaPaginada<ClienteListadoDTO>> ListarAsync(FiltroPaginado filtro,                    CancellationToken ct = default);
    Task<List<ClienteListadoDTO>>            ListarActivosAsync(                                     CancellationToken ct = default);
    Task<int>                                RegistrarAsync(RegistrarClienteDTO request,             CancellationToken ct = default);
    Task                                     ActualizarAsync(int id, ActualizarClienteDTO request,  CancellationToken ct = default);
    Task                                     EliminarAsync(int id,                                  CancellationToken ct = default);
    Task                                     RestaurarAsync(int id,                                 CancellationToken ct = default);
}
