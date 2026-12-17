using NutriNor.Compartido.Comun;
using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Entidad;

namespace NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Interface;

public interface IFormulaBalanceadoRepositorio
{
    Task<RespuestaPaginada<FormulaBalanceado>> ListarAsync(FiltroPaginado filtro,       CancellationToken ct = default);
    Task<List<FormulaBalanceado>>             ListarActivasAsync(                        CancellationToken ct = default);
    Task<FormulaBalanceado>                   ObtenerPorIdAsync(int id,                 CancellationToken ct = default);
    Task                                      AgregarAsync(FormulaBalanceado formula,   CancellationToken ct = default);
    Task                                      ActualizarAsync(FormulaBalanceado formula, CancellationToken ct = default);
}
