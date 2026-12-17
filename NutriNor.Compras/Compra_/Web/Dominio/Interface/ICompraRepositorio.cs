using NutriNor.Compartido.Comun;
using NutriNor.Compras.Compra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Compra_.Web.Dominio.Interface;

public interface ICompraRepositorio
{
    Task<Compra>                         ObtenerPorIdAsync(int id,                            CancellationToken ct = default);
    Task<RespuestaPaginada<Compra>>      ListarAsync(FiltroPaginado filtro,                    CancellationToken ct = default);
    Task<List<Compra>>                   ListarPorProveedorAsync(int idProveedor,              CancellationToken ct = default);
    Task                                 AgregarAsync(Compra compra,                          CancellationToken ct = default);
    Task                                 ActualizarAsync(Compra compra,                       CancellationToken ct = default);
    Task<bool>                           ExisteNumeroDocumentoAsync(string numero, int idTipo, int? excluirId, CancellationToken ct = default);
}
