using NutriNor.Caja.Caja_.Web.Aplicacion.DTOs;
using NutriNor.Compartido.Comun;

namespace NutriNor.Caja.Caja_.Web.Aplicacion.Ports;

/// <summary>soloDelUsuario limita la operación a las cajas de ese usuario (null = todas).</summary>
public interface ICajaCasoUso
{
    Task<CajaDetalleDTO>                    ObtenerPorIdAsync(int id, int? soloDelUsuario,              CancellationToken ct = default);
    Task<CajaDetalleDTO?>                   ObtenerCajaAbiertaAsync(int idUsuario,                      CancellationToken ct = default);
    Task<RespuestaPaginada<CajaListadoDTO>> ListarAsync(FiltroPaginado filtro, int? soloDelUsuario,      CancellationToken ct = default);
    Task<int>                               AbrirAsync(AbrirCajaDTO request, int? idUsuarioSesion,      CancellationToken ct = default);
    /// <summary>Efectivo que debería haber en la caja según sus movimientos.</summary>
    Task<decimal>                           ObtenerEfectivoAsync(int id, int? soloDelUsuario,           CancellationToken ct = default);
    /// <summary>Cierra la caja y devuelve la diferencia (contado - sistema).</summary>
    Task<decimal>                           CerrarAsync(int id, CerrarCajaDTO request, int? soloDelUsuario, CancellationToken ct = default);
    Task                                    CambiarMontoInicialAsync(int id, CambiarMontoInicialDTO request, CancellationToken ct = default);
    Task                                    EliminarAsync(int id,                                       CancellationToken ct = default);
}
