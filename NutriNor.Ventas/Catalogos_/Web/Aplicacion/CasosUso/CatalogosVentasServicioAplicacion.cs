using NutriNor.Ventas.Catalogos_.Web.Aplicacion.DTOs;
using NutriNor.Ventas.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Ventas.Catalogos_.Web.Dominio.Interface;

namespace NutriNor.Ventas.Catalogos_.Web.Aplicacion.CasosUso;

public class CatalogosVentasServicioAplicacion(ICatalogosVentasRepositorio repositorio) : ICatalogosVentasCasoUso
{
    // ── TipoComprobante ──────────────────────────────────────────────────
    public async Task<List<TipoComprobanteDTO>> ListarTiposComprobanteAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarTiposComprobanteAsync(soloActivos, ct);
        return lista.Select(x => new TipoComprobanteDTO(x.Id, x.Nombre, x.CodigoSunat, x.EsElectronico, x.Activo)).ToList();
    }

    // ── Serie ────────────────────────────────────────────────────────────
    public async Task<List<SerieDTO>> ListarSeriesAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarSeriesAsync(soloActivas, ct);
        return lista.Select(x => new SerieDTO(
            x.Id,
            x.SerieNombre,
            x.IdTipoComprobante,
            x.TipoComprobanteNav?.Nombre ?? string.Empty,
            x.Correlativo,
            x.Activo)).ToList();
    }

    public async Task<int> RegistrarSerieAsync(RegistrarSerieDTO request, CancellationToken ct = default)
    {
        var serie = Serie.Registrar(request.Serie, request.IdTipoComprobante);
        await repositorio.AgregarSerieAsync(serie, ct);
        return serie.Id;
    }

    public async Task ActualizarSerieAsync(int id, ActualizarSerieDTO request, CancellationToken ct = default)
    {
        var serie = await repositorio.ObtenerSerieAsync(id, ct);
        serie.Actualizar(request.Serie, request.IdTipoComprobante);
        if (request.Activo) serie.Activar(); else serie.Desactivar();
        await repositorio.ActualizarSerieAsync(serie, ct);
    }

    // ── AfectacionIgv ────────────────────────────────────────────────────
    public async Task<List<AfectacionIgvDTO>> ListarAfectacionesIgvAsync(CancellationToken ct = default)
    {
        var lista = await repositorio.ListarAfectacionesIgvAsync(ct);
        return lista.Select(x => new AfectacionIgvDTO(x.Id, x.Nombre, x.IdTipoImpuesto, x.EsGratuito, x.CodigoSunat)).ToList();
    }

    // ── MotivoNotaCredito ────────────────────────────────────────────────
    public async Task<List<MotivoNotaCreditoDTO>> ListarMotivosNotaCreditoAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarMotivosNotaCreditoAsync(soloActivos, ct);
        return lista.Select(x => new MotivoNotaCreditoDTO(x.Id, x.Nombre, x.CodigoSunat, x.DevuelveStock, x.Activo)).ToList();
    }

    public async Task<short> RegistrarMotivoNotaCreditoAsync(RegistrarMotivoNotaCreditoDTO request, CancellationToken ct = default)
    {
        var motivo = MotivoNotaCredito.Registrar(request.Nombre, request.CodigoSunat, request.DevuelveStock);
        await repositorio.AgregarMotivoNotaCreditoAsync(motivo, ct);
        return motivo.Id;
    }

    public async Task ActualizarMotivoNotaCreditoAsync(short id, ActualizarMotivoNotaCreditoDTO request, CancellationToken ct = default)
    {
        var motivo = await repositorio.ObtenerMotivoNotaCreditoAsync(id, ct);
        motivo.Actualizar(request.Nombre, request.CodigoSunat, request.DevuelveStock);
        if (request.Activo) motivo.Activar(); else motivo.Desactivar();
        await repositorio.ActualizarMotivoNotaCreditoAsync(motivo, ct);
    }

    // ── TasaIcbper ───────────────────────────────────────────────────────
    public async Task<List<TasaIcbperDTO>> ListarTasasIcbperAsync(CancellationToken ct = default)
    {
        var lista = await repositorio.ListarTasasIcbperAsync(ct);
        return lista.Select(x => new TasaIcbperDTO(x.Anio, x.Monto)).ToList();
    }

    public async Task RegistrarTasaIcbperAsync(RegistrarTasaIcbperDTO request, CancellationToken ct = default)
    {
        var tasa = TasaIcbper.Registrar(request.Anio, request.Monto);
        await repositorio.AgregarTasaIcbperAsync(tasa, ct);
    }

    public async Task ActualizarTasaIcbperAsync(short anio, ActualizarTasaIcbperDTO request, CancellationToken ct = default)
    {
        var tasa = await repositorio.ObtenerTasaIcbperPorAnioAsync(anio, ct)
            ?? throw new KeyNotFoundException($"Tasa ICBPER para el año {anio} no encontrada.");
        tasa.ActualizarMonto(request.Monto);
        await repositorio.ActualizarTasaIcbperAsync(tasa, ct);
    }
}
