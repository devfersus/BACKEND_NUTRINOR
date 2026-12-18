using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Bonificacion_.Web.Dominio.Interface;

public interface IBonificacionRepositorio
{
    Task<RespuestaPaginada<Bonificacion>> ListarAsync(FiltroPaginado filtro,         CancellationToken ct = default);
    Task<List<Bonificacion>>             ListarVigentesAsync(                         CancellationToken ct = default);
    Task<List<Bonificacion>>             ListarVigentesPorProductoAsync(int idProd,   CancellationToken ct = default);
    Task<List<Bonificacion>>             ListarVigentesPorCategoriaAsync(int idCat,   CancellationToken ct = default);
    Task<Bonificacion>                   ObtenerPorIdAsync(int id,                    CancellationToken ct = default);
    Task                                 AgregarAsync(Bonificacion bonificacion,      CancellationToken ct = default);
    Task                                 ActualizarAsync(Bonificacion bonificacion,   CancellationToken ct = default);
    Task<List<Bonificacion>> ListarTodasAsync(CancellationToken ct = default);
    Task AgregarVariosAsync(List<Bonificacion> bonificaciones, CancellationToken ct = default);
}
