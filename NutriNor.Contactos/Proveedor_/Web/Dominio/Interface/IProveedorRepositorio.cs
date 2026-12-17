using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Proveedor_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Proveedor_.Web.Dominio.Interface;

public interface IProveedorRepositorio
{
    Task<Proveedor>                    ObtenerPorIdAsync(int id,                               CancellationToken ct = default);
    Task<RespuestaPaginada<Proveedor>> ListarAsync(FiltroPaginado filtro,                      CancellationToken ct = default);
    Task<List<Proveedor>>              ListarActivosAsync(                                     CancellationToken ct = default);
    Task                               AgregarAsync(Proveedor proveedor,                      CancellationToken ct = default);
    Task                               ActualizarAsync(Proveedor proveedor,                   CancellationToken ct = default);
}
