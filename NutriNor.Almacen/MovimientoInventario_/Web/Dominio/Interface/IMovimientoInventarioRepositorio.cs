using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Entidad;
using NutriNor.Compartido.Comun;

namespace NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Interface;

public interface IMovimientoInventarioRepositorio
{
    Task<MovimientoInventario>                    ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<RespuestaPaginada<MovimientoInventario>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<MovimientoInventario>>              ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default);
    Task<List<MovimientoInventario>>              ListarPorOrigenAsync(string origen, int idOrigen, CancellationToken ct = default);
    Task                                          AgregarAsync(MovimientoInventario movimiento, CancellationToken ct = default);
    Task                                          ActualizarAsync(MovimientoInventario movimiento, CancellationToken ct = default);
}
