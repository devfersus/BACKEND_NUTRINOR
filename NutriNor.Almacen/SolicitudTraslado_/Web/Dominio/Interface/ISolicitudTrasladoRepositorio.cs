using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Entidad;
using NutriNor.Compartido.Comun;

namespace NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Interface;

public interface ISolicitudTrasladoRepositorio
{
    Task<SolicitudTraslado>                    ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<RespuestaPaginada<SolicitudTraslado>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<SolicitudTraslado>>              ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default);
    Task<List<SolicitudTraslado>>              ListarPorEstadoAsync(string estado, CancellationToken ct = default);
    Task                                       AgregarAsync(SolicitudTraslado solicitud, CancellationToken ct = default);
    Task                                       ActualizarAsync(SolicitudTraslado solicitud, CancellationToken ct = default);
}
