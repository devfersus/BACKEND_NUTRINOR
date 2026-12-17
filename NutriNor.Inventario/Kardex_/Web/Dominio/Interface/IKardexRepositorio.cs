using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Kardex_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Kardex_.Web.Dominio.Interface;

public interface IKardexRepositorio
{
    Task<RespuestaPaginada<Kardex>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<Kardex>>              ListarPorProductoAsync(int idProducto, CancellationToken ct = default);
    Task<List<Kardex>>              ListarPorProductoYAlmacenAsync(int idProducto, int idAlmacen, CancellationToken ct = default);
    Task<Kardex>                    ObtenerPorIdAsync(long id, CancellationToken ct = default);
    Task                            AgregarAsync(Kardex kardex, CancellationToken ct = default);
}
