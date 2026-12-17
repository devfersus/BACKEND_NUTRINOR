using NutriNor.Compartido.Comun;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

namespace NutriNor.Produccion.LoteProduccion_.Web.Dominio.Interface;

public interface ILoteProduccionRepositorio
{
    Task<LoteProduccion>                        ObtenerPorIdAsync(int id,                                   CancellationToken ct = default);
    Task<RespuestaPaginada<LoteProduccion>>     ListarAsync(FiltroPaginado filtro,                          CancellationToken ct = default);
    Task<List<LoteProduccion>>                  ListarPorEstadoAsync(string estado,                        CancellationToken ct = default);
    Task<bool>                                  ExisteNumeroLoteAsync(string numeroLote, int? excluirId,   CancellationToken ct = default);
    Task                                        AgregarAsync(LoteProduccion lote,                          CancellationToken ct = default);
    Task                                        ActualizarAsync(LoteProduccion lote,                       CancellationToken ct = default);

    // Pasos
    Task<PasoProduccion>                        ObtenerPasoPorIdAsync(int idPaso,                          CancellationToken ct = default);
    Task                                        AgregarPasoAsync(PasoProduccion paso,                      CancellationToken ct = default);
    Task                                        ActualizarPasoAsync(PasoProduccion paso,                   CancellationToken ct = default);
    Task                                        EliminarPasoAsync(PasoProduccion paso,                     CancellationToken ct = default);
}
