using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Cliente_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Cliente_.Web.Dominio.Interface;

public interface IClienteRepositorio
{
    Task<Cliente>                     ObtenerPorIdAsync(int id,                           CancellationToken ct = default);
    Task<RespuestaPaginada<Cliente>>  ListarAsync(FiltroPaginado filtro,                  CancellationToken ct = default);
    Task<List<Cliente>>               ListarActivosAsync(                                 CancellationToken ct = default);
    Task                              AgregarAsync(Cliente cliente,                       CancellationToken ct = default);
    Task                              ActualizarAsync(Cliente cliente,                    CancellationToken ct = default);
    Task<bool>                        ExisteDocumentoAsync(string numeroDoc, int? excluirId, CancellationToken ct = default);
}
