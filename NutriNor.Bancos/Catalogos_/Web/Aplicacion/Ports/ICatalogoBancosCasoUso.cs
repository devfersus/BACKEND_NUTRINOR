using NutriNor.Bancos.Catalogos_.Web.Aplicacion.DTOs;

namespace NutriNor.Bancos.Catalogos_.Web.Aplicacion.Ports;

public interface ICatalogoBancosCasoUso
{
    // Moneda
    Task<List<MonedaDTO>>      ListarMonedasAsync(bool soloActivas = true,                         CancellationToken ct = default);

    // TipoCuenta
    Task<List<TipoCuentaDTO>>  ListarTiposCuentaAsync(                                             CancellationToken ct = default);

    // MetodoPago
    Task<List<MetodoPagoDTO>>  ListarMetodosPagoAsync(bool soloActivos = true,                     CancellationToken ct = default);

    // TipoConcepto
    Task<List<TipoConceptoDTO>> ListarTiposConceptoAsync(                                          CancellationToken ct = default);

    // Concepto
    Task<List<ConceptoDTO>>    ListarConceptosAsync(bool soloActivos = true,                       CancellationToken ct = default);
    Task<int>                  RegistrarConceptoAsync(RegistrarConceptoDTO r,                      CancellationToken ct = default);
    Task                       ActualizarConceptoAsync(int id, ActualizarConceptoDTO r,            CancellationToken ct = default);
}
