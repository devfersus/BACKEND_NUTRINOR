using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Kardex_.Web.Aplicacion.DTOs;

namespace NutriNor.Inventario.Kardex_.Web.Aplicacion.Ports;

public interface IKardexCasoUso
{
    Task<RespuestaPaginada<KardexListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default);
    Task<List<KardexListadoDTO>>             ListarPorProductoAsync(int idProducto, CancellationToken ct = default);
    Task<KardexDetalleDTO>                   ObtenerPorIdAsync(long id, CancellationToken ct = default);
    Task<long>                               RegistrarAsync(RegistrarKardexDTO request, CancellationToken ct = default);
}
