using NutriNor.Almacen.TomaInventario_.Web.Aplicacion.DTOs;
using NutriNor.Compartido.Comun;

namespace NutriNor.Almacen.TomaInventario_.Web.Aplicacion.Ports;

public interface ITomaInventarioCasoUso
{
    Task<TomaInventarioDetalleDTO>              ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<RespuestaPaginada<TomaInventarioListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<TomaInventarioListadoDTO>>        ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default);
    Task<int>                                   AbrirAsync(AbrirTomaInventarioDTO request, CancellationToken ct = default);
    Task                                        AgregarDetalleAsync(int idToma, AgregarDetalleTomaDTO request, CancellationToken ct = default);
    Task                                        RegistrarConteoAsync(int idToma, RegistrarConteoDTO request, CancellationToken ct = default);
    Task RegistrarConteosAsync(int idToma, List<ConteoProductoDTO> conteos, CancellationToken ct = default);
    Task                                        AjustarDetalleAsync(int idToma, int idDetalle, CancellationToken ct = default);
    Task                                        CerrarAsync(int id, CancellationToken ct = default);
}
