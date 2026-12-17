using NutriNor.Bancos.Catalogos_.Web.Aplicacion.DTOs;
using NutriNor.Bancos.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Bancos.Catalogos_.Web.Dominio.Interface;

namespace NutriNor.Bancos.Catalogos_.Web.Aplicacion.CasosUso;

public class CatalogoBancosServicioAplicacion(ICatalogoBancosRepositorio catalogoRepositorio) : ICatalogoBancosCasoUso
{
    // ── Moneda ───────────────────────────────────────────────────────────
    public async Task<List<MonedaDTO>> ListarMonedasAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var lista = await catalogoRepositorio.ListarMonedasAsync(soloActivas, ct);
        return lista.Select(x => new MonedaDTO(x.Id, x.Nombre, x.Simbolo, x.CodigoIso, x.Activo)).ToList();
    }

    // ── TipoCuenta ───────────────────────────────────────────────────────
    public async Task<List<TipoCuentaDTO>> ListarTiposCuentaAsync(CancellationToken ct = default)
    {
        var lista = await catalogoRepositorio.ListarTiposCuentaAsync(ct);
        return lista.Select(x => new TipoCuentaDTO(x.Id, x.Nombre)).ToList();
    }

    // ── MetodoPago ───────────────────────────────────────────────────────
    public async Task<List<MetodoPagoDTO>> ListarMetodosPagoAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var lista = await catalogoRepositorio.ListarMetodosPagoAsync(soloActivos, ct);
        return lista.Select(x => new MetodoPagoDTO(x.Id, x.Nombre, x.Activo)).ToList();
    }

    // ── TipoConcepto ─────────────────────────────────────────────────────
    public async Task<List<TipoConceptoDTO>> ListarTiposConceptoAsync(CancellationToken ct = default)
    {
        var lista = await catalogoRepositorio.ListarTiposConceptoAsync(ct);
        return lista.Select(x => new TipoConceptoDTO(x.Id, x.Nombre)).ToList();
    }

    // ── Concepto ─────────────────────────────────────────────────────────
    public async Task<List<ConceptoDTO>> ListarConceptosAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var lista = await catalogoRepositorio.ListarConceptosAsync(soloActivos, ct);
        return lista.Select(x => new ConceptoDTO(x.Id, x.Nombre, x.IdTipoConcepto, x.Pide, x.EsSistema, x.Activo)).ToList();
    }

    public async Task<int> RegistrarConceptoAsync(RegistrarConceptoDTO r, CancellationToken ct = default)
    {
        var concepto = Concepto.Registrar(r.Nombre, r.IdTipoConcepto, r.Pide, r.EsSistema);
        await catalogoRepositorio.AgregarConceptoAsync(concepto, ct);
        return concepto.Id;
    }

    public async Task ActualizarConceptoAsync(int id, ActualizarConceptoDTO r, CancellationToken ct = default)
    {
        var concepto = await catalogoRepositorio.ObtenerConceptoAsync(id, ct);
        concepto.Actualizar(r.Nombre, r.IdTipoConcepto, r.Pide);
        if (r.Activo) concepto.Activar(); else concepto.Desactivar();
        await catalogoRepositorio.ActualizarConceptoAsync(concepto, ct);
    }
}
