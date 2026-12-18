using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Descuento_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Descuento_.Web.Dominio.Interface;

public interface IDescuentoRepositorio
{
    Task<RespuestaPaginada<Descuento>> ListarAsync(FiltroPaginado filtro,     CancellationToken ct = default);
    Task<List<Descuento>>              ListarVigentesAsync(                    CancellationToken ct = default);
    Task<Descuento>                    ObtenerPorIdAsync(int id,               CancellationToken ct = default);
    Task                               AgregarAsync(Descuento descuento,       CancellationToken ct = default);
    Task                               ActualizarAsync(Descuento descuento,    CancellationToken ct = default);
    Task<List<Descuento>> ListarTodosAsync(CancellationToken ct = default);
    Task AgregarVariosAsync(List<Descuento> descuentos, CancellationToken ct = default);
}
