using NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.Catalogos_.Web.Dominio.Interface;

public interface ICatalogoBancosRepositorio
{
    // Moneda
    Task<List<Moneda>>      ListarMonedasAsync(bool soloActivas = true,          CancellationToken ct = default);

    // TipoCuenta
    Task<List<TipoCuenta>>  ListarTiposCuentaAsync(                              CancellationToken ct = default);

    // MetodoPago
    Task<List<MetodoPago>>  ListarMetodosPagoAsync(bool soloActivos = true,      CancellationToken ct = default);

    // TipoConcepto
    Task<List<TipoConcepto>> ListarTiposConceptoAsync(                           CancellationToken ct = default);

    // Concepto
    Task<List<Concepto>>    ListarConceptosAsync(bool soloActivos = true,        CancellationToken ct = default);
    Task<Concepto>          ObtenerConceptoAsync(int id,                         CancellationToken ct = default);
    Task                    AgregarConceptoAsync(Concepto concepto,              CancellationToken ct = default);
    Task                    ActualizarConceptoAsync(Concepto concepto,           CancellationToken ct = default);
}
