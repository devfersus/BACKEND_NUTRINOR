using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Empleado_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Empleado_.Web.Dominio.Interface;

public interface IEmpleadoRepositorio
{
    Task<Empleado>                    ObtenerPorIdAsync(int id,                              CancellationToken ct = default);
    Task<RespuestaPaginada<Empleado>> ListarAsync(FiltroPaginado filtro,                     CancellationToken ct = default);
    Task<List<Empleado>>              ListarActivosAsync(                                    CancellationToken ct = default);
    Task                              AgregarAsync(Empleado empleado,                        CancellationToken ct = default);
    Task                              ActualizarAsync(Empleado empleado,                     CancellationToken ct = default);
    Task<bool>                        ExisteDocumentoAsync(string numeroDoc, int? excluirId, CancellationToken ct = default);
}
