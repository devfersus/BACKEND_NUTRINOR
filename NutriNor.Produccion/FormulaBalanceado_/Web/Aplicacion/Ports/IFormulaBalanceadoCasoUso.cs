using NutriNor.Compartido.Comun;
using NutriNor.Produccion.FormulaBalanceado_.Web.Aplicacion.DTOs;

namespace NutriNor.Produccion.FormulaBalanceado_.Web.Aplicacion.Ports;

public interface IFormulaBalanceadoCasoUso
{
    Task<RespuestaPaginada<FormulaBalanceadoListadoDTO>> ListarAsync(FiltroPaginado filtro,                      CancellationToken ct = default);
    Task<List<FormulaBalanceadoListadoDTO>>             ListarActivasAsync(                                      CancellationToken ct = default);
    Task<FormulaBalanceadoDetalleDTO>                   ObtenerPorIdAsync(int id,                               CancellationToken ct = default);
    Task<int>                                           RegistrarAsync(RegistrarFormulaBalanceadoDTO request,    CancellationToken ct = default);
    Task                                                ActualizarAsync(int id, ActualizarFormulaBalanceadoDTO r, CancellationToken ct = default);
    Task                                                DesactivarAsync(int id,                                  CancellationToken ct = default);
    Task                                                ActivarAsync(int id,                                     CancellationToken ct = default);
}
