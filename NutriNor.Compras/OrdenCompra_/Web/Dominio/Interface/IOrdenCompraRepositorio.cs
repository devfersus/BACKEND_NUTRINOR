using NutriNor.Compartido.Comun;
using NutriNor.Compras.OrdenCompra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.OrdenCompra_.Web.Dominio.Interface;

public interface IOrdenCompraRepositorio
{
    Task<OrdenCompra>                       ObtenerPorIdAsync(int id,                              CancellationToken ct = default);
    Task<RespuestaPaginada<OrdenCompra>>    ListarAsync(FiltroPaginado filtro,                      CancellationToken ct = default);
    Task<List<OrdenCompra>>                 ListarPendientesAsync(int? idProveedor,                 CancellationToken ct = default);
    Task                                    AgregarAsync(OrdenCompra orden,                        CancellationToken ct = default);
    Task                                    ActualizarAsync(OrdenCompra orden,                     CancellationToken ct = default);
}
