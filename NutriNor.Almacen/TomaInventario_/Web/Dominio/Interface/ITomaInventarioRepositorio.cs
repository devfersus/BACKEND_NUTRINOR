using NutriNor.Almacen.TomaInventario_.Web.Dominio.Entidad;
using NutriNor.Compartido.Comun;

namespace NutriNor.Almacen.TomaInventario_.Web.Dominio.Interface;

public interface ITomaInventarioRepositorio
{
    Task<TomaInventario>                    ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<RespuestaPaginada<TomaInventario>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<TomaInventario>>              ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default);
    Task<TomaInventario?>                   ObtenerAbiertaPorAlmacenAsync(int idAlmacen, CancellationToken ct = default);
    Task<List<(int IdProducto, decimal Stock)>> ObtenerStockAlmacenAsync(int idAlmacen, CancellationToken ct = default);
    Task                                    AgregarAsync(TomaInventario toma, CancellationToken ct = default);
    Task                                    ActualizarAsync(TomaInventario toma, CancellationToken ct = default);
    Task<DetalleTomaInventario?>            ObtenerDetalleAsync(int idDetalle, CancellationToken ct = default);
    Task                                    AgregarHistorialAsync(HistorialTomaInventario historial, CancellationToken ct = default);
}
