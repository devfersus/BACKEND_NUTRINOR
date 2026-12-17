using NutriNor.Compartido.Comun;
using NutriNor.Ventas.Proforma_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Proforma_.Web.Dominio.Interface;

public interface IProformaRepositorio
{
    Task<Proforma>                    ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<RespuestaPaginada<Proforma>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<Proforma>>              ListarPorClienteAsync(int idCliente, CancellationToken ct = default);
    Task                              AgregarAsync(Proforma proforma, CancellationToken ct = default);
    Task                              ActualizarAsync(Proforma proforma, CancellationToken ct = default);
}
