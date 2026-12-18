using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;
using NutriNor.Compartido.Comun;
using NutriNor.Produccion.FormulaBalanceado_.Web.Aplicacion.DTOs;
using NutriNor.Produccion.FormulaBalanceado_.Web.Aplicacion.Ports;
using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Entidad;
using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Interface;

namespace NutriNor.Produccion.FormulaBalanceado_.Web.Aplicacion.CasosUso;

public class FormulaBalanceadoServicioAplicacion(IFormulaBalanceadoRepositorio repositorio, IConversorUnidades conversor) : IFormulaBalanceadoCasoUso
{
    public async Task<RespuestaPaginada<FormulaBalanceadoListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<FormulaBalanceadoListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<FormulaBalanceadoListadoDTO>> ListarActivasAsync(CancellationToken ct = default)
    {
        var lista = await repositorio.ListarActivasAsync(ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<FormulaBalanceadoDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var formula = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(formula);
    }

    public async Task<int> RegistrarAsync(RegistrarFormulaBalanceadoDTO request, CancellationToken ct = default)
    {
        await ValidarUnidadesAsync(request.Insumos.Select(i => (i.IdProducto, i.IdUnidadMedida)), ct);
        var formula = FormulaBalanceado.Registrar(request.Nombre, request.Descripcion, request.IdProducto);

        foreach (var ins in request.Insumos)
            formula.Insumos.Add(FormulaInsumo.Crear(0, ins.IdProducto, ins.IdAlmacen,
                ins.IdUnidadMedida, ins.Cantidad, ins.Descripcion));

        await repositorio.AgregarAsync(formula, ct);
        return formula.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarFormulaBalanceadoDTO request, CancellationToken ct = default)
    {
        await ValidarUnidadesAsync(request.Insumos.Select(i => (i.IdProducto, i.IdUnidadMedida)), ct);
        var formula = await repositorio.ObtenerPorIdAsync(id, ct);
        formula.Actualizar(request.Nombre, request.Descripcion, request.IdProducto);

        formula.Insumos.Clear();
        foreach (var ins in request.Insumos)
            formula.Insumos.Add(FormulaInsumo.Crear(id, ins.IdProducto, ins.IdAlmacen,
                ins.IdUnidadMedida, ins.Cantidad, ins.Descripcion));

        await repositorio.ActualizarAsync(formula, ct);
    }

    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var formula = await repositorio.ObtenerPorIdAsync(id, ct);
        formula.Desactivar();
        await repositorio.ActualizarAsync(formula, ct);
    }

    public async Task ActivarAsync(int id, CancellationToken ct = default)
    {
        var formula = await repositorio.ObtenerPorIdAsync(id, ct);
        formula.Activar();
        await repositorio.ActualizarAsync(formula, ct);
    }

    /// <summary>Sin equivalencia no se podría descontar el insumo al iniciar el lote: se avisa desde la fórmula.</summary>
    private async Task ValidarUnidadesAsync(IEnumerable<(int IdProducto, int IdUnidad)> insumos, CancellationToken ct)
    {
        foreach (var (idProducto, idUnidad) in insumos)
            await conversor.FactorAsync(idProducto, idUnidad, ct);
    }

    // ── Mapeos ────────────────────────────────────────────────────────────
    private static FormulaBalanceadoListadoDTO ToListadoDTO(FormulaBalanceado f) =>
        new(f.Id, f.Nombre, f.Descripcion, f.IdProducto, f.Insumos.Count, f.Activo, f.FechaRegistro);

    private static FormulaBalanceadoDetalleDTO ToDetalleDTO(FormulaBalanceado f) =>
        new(f.Id, f.Nombre, f.Descripcion, f.IdProducto, f.Activo, f.FechaRegistro,
            f.Insumos.Select(i => new FormulaInsumoDTO(
                i.IdFormulaInsumo, i.IdProducto, i.IdAlmacen,
                i.IdUnidadMedida, i.Cantidad, i.Descripcion)).ToList());
}
