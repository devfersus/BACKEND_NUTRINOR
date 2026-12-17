using NutriNor.Caja.Caja_.Web.Dominio.Entidad;
using NutriNor.Compartido.Comun;

namespace NutriNor.Caja.Caja_.Web.Dominio.Interface;

public interface ICajaRepositorio
{
    Task<Entidad.Caja>                       ObtenerPorIdAsync(int id,                              CancellationToken ct = default);
    Task<Entidad.Caja?>                      ObtenerCajaAbiertaAsync(int idUsuario,                 CancellationToken ct = default);
    Task<RespuestaPaginada<Entidad.Caja>>    ListarAsync(FiltroPaginado filtro,                      CancellationToken ct = default);
    Task                                     RegistrarAsync(Entidad.Caja caja,                      CancellationToken ct = default);
    Task                                     ActualizarAsync(Entidad.Caja caja,                     CancellationToken ct = default);
}
