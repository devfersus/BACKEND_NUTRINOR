using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Proveedor_.Web.Aplicacion.DTOs;

namespace NutriNor.Contactos.Proveedor_.Web.Aplicacion.Ports;

public interface IProveedorCasoUso
{
    Task<ProveedorDetalleDTO>                   ObtenerPorIdAsync(int id,                                CancellationToken ct = default);
    Task<RespuestaPaginada<ProveedorListadoDTO>> ListarAsync(FiltroPaginado filtro,                       CancellationToken ct = default);
    Task<List<ProveedorListadoDTO>>             ListarActivosAsync(                                       CancellationToken ct = default);
    Task<int>                                   RegistrarAsync(RegistrarProveedorDTO request,             CancellationToken ct = default);
    Task                                        ActualizarAsync(int id, ActualizarProveedorDTO request,  CancellationToken ct = default);
    Task                                        EliminarAsync(int id,                                    CancellationToken ct = default);
    Task                                        RestaurarAsync(int id,                                   CancellationToken ct = default);
}
