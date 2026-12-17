using NutriNor.Compartido.Comun;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.CreditoCompra_.Web.Dominio.Interface;

public interface ICreditoCompraRepositorio
{
    Task<CreditoCompra>                        ObtenerPorIdAsync(int id,                               CancellationToken ct = default);
    Task<RespuestaPaginada<CreditoCompra>>     ListarAsync(FiltroPaginado filtro,                       CancellationToken ct = default);
    Task<List<CreditoCompra>>                  ListarPorProveedorAsync(int idProveedor,                CancellationToken ct = default);
    Task<List<CreditoCompra>>                  ListarPendientesAsync(                                  CancellationToken ct = default);
    Task<List<CreditoCompra>>                  ListarPagadosAsync(                                     CancellationToken ct = default);
    Task                                       AgregarAsync(CreditoCompra credito,                    CancellationToken ct = default);
    Task                                       ActualizarAsync(CreditoCompra credito,                 CancellationToken ct = default);
    Task<LetraCredito?>                        ObtenerLetraPorIdAsync(int idLetra,                    CancellationToken ct = default);
    Task                                       ActualizarLetraAsync(LetraCredito letra,               CancellationToken ct = default);
}
