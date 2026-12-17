using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Empleado_.Web.Aplicacion.DTOs;

namespace NutriNor.Contactos.Empleado_.Web.Aplicacion.Ports;

public interface IEmpleadoCasoUso
{
    Task<EmpleadoDetalleDTO>                   ObtenerPorIdAsync(int id,                               CancellationToken ct = default);
    Task<RespuestaPaginada<EmpleadoListadoDTO>> ListarAsync(FiltroPaginado filtro,                      CancellationToken ct = default);
    Task<List<EmpleadoListadoDTO>>             ListarActivosAsync(                                      CancellationToken ct = default);
    Task<int>                                  RegistrarAsync(RegistrarEmpleadoDTO request,             CancellationToken ct = default);
    Task                                       ActualizarAsync(int id, ActualizarEmpleadoDTO request,  CancellationToken ct = default);
    Task                                       EliminarAsync(int id,                                   CancellationToken ct = default);
    Task                                       RestaurarAsync(int id,                                  CancellationToken ct = default);
}
