using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.DTOs;
using NutriNor.Compartido.Comun;

namespace NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.Ports;

public interface ISolicitudTrasladoCasoUso
{
    Task<SolicitudTrasladoDetalleDTO>              ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<RespuestaPaginada<SolicitudTrasladoListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<SolicitudTrasladoListadoDTO>>        ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default);
    Task<List<SolicitudTrasladoListadoDTO>>        ListarPorEstadoAsync(string estado, CancellationToken ct = default);
    Task<int>                                      RegistrarAsync(RegistrarSolicitudTrasladoDTO request, CancellationToken ct = default);
    Task                                           AprobarAsync(int id, AprobarSolicitudTrasladoDTO request, CancellationToken ct = default);
    Task                                           RechazarAsync(int id, RechazarSolicitudTrasladoDTO request, CancellationToken ct = default);
    Task                                           CompletarAsync(int id, CompletarSolicitudTrasladoDTO request, CancellationToken ct = default);
}
