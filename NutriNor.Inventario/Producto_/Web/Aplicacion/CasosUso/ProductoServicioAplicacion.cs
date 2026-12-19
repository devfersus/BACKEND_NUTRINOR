using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Producto_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;
using NutriNor.Inventario.Producto_.Web.Dominio.Interface;

namespace NutriNor.Inventario.Producto_.Web.Aplicacion.CasosUso;

public class ProductoServicioAplicacion(IProductoRepositorio productoRepositorio, IFuncionesBd funcionesBd) : IProductoCasoUso
{
    // ── Producto ─────────────────────────────────────────────────────────
    public async Task<ProductoDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var p = await productoRepositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(p);
    }

    public async Task<RespuestaPaginada<ProductoListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await productoRepositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<ProductoListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<ProductoListadoDTO>> ListarActivosAsync(CancellationToken ct = default)
    {
        var lista = await productoRepositorio.ListarActivosAsync(ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarProductoDTO r, CancellationToken ct = default)
    {
        await ValidarCodigoInternoAsync(0, r.CodigoInterno, ct);
        var producto = Producto.Registrar(
            r.Descripcion,
            r.IdTipoProducto,
            r.IdCategoria,
            r.IdUnidadMedida,
            r.CodigoBarra,
            r.CodigoInterno,
            r.IdUnidadSunat,
            r.PrecioVenta,
            r.PrecioCompra,
            r.PorcentajeGanancia,
            r.StockMinimo,
            r.StockMaximo,
            r.IdTipoImpuestoVenta,
            r.AfectoIcbper,
            r.IdAlmacen);

        await productoRepositorio.AgregarAsync(producto, ct);
        return producto.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarProductoDTO r, CancellationToken ct = default)
    {
        await ValidarCodigoInternoAsync(id, r.CodigoInterno, ct);
        var producto = await productoRepositorio.ObtenerPorIdAsync(id, ct);

        // Registrar historial si cambió el precio
        if (producto.PrecioVenta != r.PrecioVenta)
        {
            var historial = ProductoHistorialPrecio.Registrar(id, producto.PrecioVenta, r.PrecioVenta, null);
            await productoRepositorio.AgregarHistorialPrecioAsync(historial, ct);
        }

        producto.Actualizar(
            r.Descripcion,
            r.IdTipoProducto,
            r.IdCategoria,
            r.IdUnidadMedida,
            r.CodigoBarra,
            r.CodigoInterno,
            r.IdUnidadSunat,
            r.PrecioVenta,
            r.PrecioCompra,
            r.PorcentajeGanancia,
            r.StockMinimo,
            r.StockMaximo,
            r.IdTipoImpuestoVenta,
            r.AfectoIcbper,
            r.IdAlmacen);

        await productoRepositorio.ActualizarAsync(producto, ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var producto = await productoRepositorio.ObtenerPorIdAsync(id, ct);
        producto.EliminarLogico();
        await productoRepositorio.ActualizarAsync(producto, ct);
    }

    public async Task RestaurarAsync(int id, CancellationToken ct = default)
    {
        var producto = await productoRepositorio.ObtenerPorIdAsync(id, ct);
        producto.Restaurar();
        await productoRepositorio.ActualizarAsync(producto, ct);
    }

    public async Task ActualizarImagenAsync(int id, string? rutaImagen, CancellationToken ct = default)
    {
        var producto = await productoRepositorio.ObtenerPorIdAsync(id, ct);
        producto.ActualizarImagen(rutaImagen);
        await productoRepositorio.ActualizarAsync(producto, ct);
    }

    // ── Stock ────────────────────────────────────────────────────────────
    public async Task<List<StockAlmacenDTO>> ListarStocksPorProductoAsync(int idProducto, CancellationToken ct = default)
    {
        var lista = await productoRepositorio.ListarStocksPorProductoAsync(idProducto, ct);
        return lista.Select(x => new StockAlmacenDTO(x.Id, x.IdProducto, x.IdAlmacen, x.Stock)).ToList();
    }

    public async Task AjustarStockAsync(int idProducto, int idAlmacen, decimal nuevoStock, CancellationToken ct = default)
    {
        var stock = await productoRepositorio.ObtenerStockAsync(idProducto, idAlmacen, ct);
        if (stock is null)
        {
            var nuevo = StockAlmacen.Registrar(idProducto, idAlmacen, nuevoStock);
            await productoRepositorio.AgregarStockAsync(nuevo, ct);
        }
        else
        {
            stock.AjustarStock(nuevoStock);
            await productoRepositorio.ActualizarStockAsync(stock, ct);
        }
    }

    // ── Lotes ────────────────────────────────────────────────────────────
    public async Task<List<ProductoLoteDTO>> ListarLotesAsync(int idProducto, CancellationToken ct = default)
    {
        var lista = await productoRepositorio.ListarLotesPorProductoAsync(idProducto, ct);
        return lista.Select(ToLoteDTO).ToList();
    }

    public async Task<int> RegistrarLoteAsync(RegistrarProductoLoteDTO r, CancellationToken ct = default)
    {
        var lote = ProductoLote.Registrar(r.IdProducto, r.IdAlmacen, r.CodigoLote, r.FechaVencimiento, r.Cantidad);
        await productoRepositorio.AgregarLoteAsync(lote, ct);
        return lote.Id;
    }

    public async Task ActualizarLoteAsync(int id, ActualizarProductoLoteDTO r, CancellationToken ct = default)
    {
        var lote = await productoRepositorio.ObtenerLoteAsync(id, ct);
        lote.ActualizarCantidad(r.Cantidad);
        if (r.Activo) lote.Activar(); else lote.Desactivar();
        await productoRepositorio.ActualizarLoteAsync(lote, ct);
    }

    // ── Precios unidad ───────────────────────────────────────────────────
    public async Task<List<ProductoPrecioUnidadDTO>> ListarPreciosUnidadAsync(int idProducto, CancellationToken ct = default)
    {
        var lista = await productoRepositorio.ListarPreciosUnidadAsync(idProducto, ct);
        return lista.Select(x => new ProductoPrecioUnidadDTO(x.Id, x.IdProducto, x.IdUnidadMedida, x.Factor, x.PrecioVenta)).ToList();
    }

    public async Task<int> RegistrarPrecioUnidadAsync(RegistrarPrecioUnidadDTO r, CancellationToken ct = default)
    {
        var precio = ProductoPrecioUnidad.Registrar(r.IdProducto, r.IdUnidadMedida, r.Factor, r.PrecioVenta);
        await productoRepositorio.AgregarPrecioUnidadAsync(precio, ct);
        return precio.Id;
    }

    public async Task ActualizarPrecioUnidadAsync(int id, ActualizarPrecioUnidadDTO r, CancellationToken ct = default)
    {
        var precio = await productoRepositorio.ObtenerPrecioUnidadAsync(id, ct);
        precio.Actualizar(r.Factor, r.PrecioVenta);
        await productoRepositorio.ActualizarPrecioUnidadAsync(precio, ct);
    }

    public async Task EliminarPrecioUnidadAsync(int id, CancellationToken ct = default) =>
        await productoRepositorio.EliminarPrecioUnidadAsync(id, ct);

    // ── Precios almacén ──────────────────────────────────────────────────
    public async Task<List<ProductoPrecioAlmacenDTO>> ListarPreciosAlmacenAsync(int idProducto, CancellationToken ct = default)
    {
        var lista = await productoRepositorio.ListarPreciosAlmacenAsync(idProducto, ct);
        return lista.Select(x => new ProductoPrecioAlmacenDTO(x.Id, x.IdProducto, x.IdAlmacen, x.PrecioVenta)).ToList();
    }

    public async Task<int> RegistrarPrecioAlmacenAsync(RegistrarPrecioAlmacenDTO r, CancellationToken ct = default)
    {
        var precio = ProductoPrecioAlmacen.Registrar(r.IdProducto, r.IdAlmacen, r.PrecioVenta);
        await productoRepositorio.AgregarPrecioAlmacenAsync(precio, ct);
        return precio.Id;
    }

    public async Task ActualizarPrecioAlmacenAsync(int id, ActualizarPrecioAlmacenDTO r, CancellationToken ct = default)
    {
        var precio = await productoRepositorio.ObtenerPrecioAlmacenAsync(id, ct);
        precio.ActualizarPrecio(r.PrecioVenta);
        await productoRepositorio.ActualizarPrecioAlmacenAsync(precio, ct);
    }

    public async Task EliminarPrecioAlmacenAsync(int id, CancellationToken ct = default) =>
        await productoRepositorio.EliminarPrecioAlmacenAsync(id, ct);

    // ── Componentes ──────────────────────────────────────────────────────
    public async Task<List<ProductoComponenteDTO>> ListarComponentesAsync(int idProducto, CancellationToken ct = default)
    {
        var lista = await productoRepositorio.ListarComponentesAsync(idProducto, ct);
        return lista.Select(x => new ProductoComponenteDTO(x.Id, x.IdProducto, x.IdComponente, x.Cantidad)).ToList();
    }

    public async Task<int> RegistrarComponenteAsync(RegistrarComponenteDTO r, CancellationToken ct = default)
    {
        var comp = ProductoComponente.Registrar(r.IdProducto, r.IdComponente, r.Cantidad);
        await productoRepositorio.AgregarComponenteAsync(comp, ct);
        return comp.Id;
    }

    public async Task ActualizarComponenteAsync(int id, ActualizarComponenteDTO r, CancellationToken ct = default)
    {
        var comp = await productoRepositorio.ObtenerComponenteAsync(id, ct);
        comp.ActualizarCantidad(r.Cantidad);
        await productoRepositorio.ActualizarComponenteAsync(comp, ct);
    }

    public async Task EliminarComponenteAsync(int id, CancellationToken ct = default) =>
        await productoRepositorio.EliminarComponenteAsync(id, ct);

    // ── Variante-valores ─────────────────────────────────────────────────
    public async Task<List<ProductoVarianteValorDTO>> ListarVarianteValoresAsync(int idProducto, CancellationToken ct = default)
    {
        var lista = await productoRepositorio.ListarVarianteValoresAsync(idProducto, ct);
        return lista.Select(x => new ProductoVarianteValorDTO(x.Id, x.IdProducto, x.IdVarianteValor)).ToList();
    }

    public async Task<int> AsignarVarianteValorAsync(AsignarVarianteValorDTO r, CancellationToken ct = default)
    {
        var pvv = ProductoVarianteValor.Registrar(r.IdProducto, r.IdVarianteValor);
        await productoRepositorio.AgregarVarianteValorAsync(pvv, ct);
        return pvv.Id;
    }

    public async Task EliminarVarianteValorAsync(int id, CancellationToken ct = default) =>
        await productoRepositorio.EliminarVarianteValorAsync(id, ct);

    // ── Historial ────────────────────────────────────────────────────────
    public async Task<List<ProductoHistorialPrecioDTO>> ListarHistorialPrecioAsync(int idProducto, CancellationToken ct = default)
    {
        var lista = await productoRepositorio.ListarHistorialPrecioAsync(idProducto, ct);
        return lista.Select(x => new ProductoHistorialPrecioDTO(
            x.Id, x.IdProducto, x.PrecioVentaAnterior, x.PrecioVentaNuevo, x.Fecha, x.IdUsuario)).ToList();
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static ProductoListadoDTO ToListadoDTO(Producto p) =>
        new(p.Id, p.Descripcion, p.IdTipoProducto, p.IdCategoria, p.IdUnidadMedida,
            p.CodigoBarra, p.CodigoInterno, p.PrecioVenta, p.PrecioCompra, p.CostoPromedio, p.Activo, p.IdAlmacen);

    private static ProductoDetalleDTO ToDetalleDTO(Producto p) =>
        new(p.Id,
            p.Descripcion,
            p.IdTipoProducto,
            p.IdCategoria,
            p.IdUnidadMedida,
            p.CodigoBarra,
            p.CodigoInterno,
            p.IdUnidadSunat,
            p.PrecioVenta,
            p.PrecioCompra,
            p.CostoPromedio,
            p.PorcentajeGanancia,
            p.StockMinimo,
            p.StockMaximo,
            p.IdTipoImpuestoVenta,
            p.AfectoIcbper,
            p.Imagen,
            p.Activo,
            p.FechaRegistro,
            p.FechaEliminacion,
            p.Stocks.Select(s => new StockAlmacenDTO(s.Id, s.IdProducto, s.IdAlmacen, s.Stock)).ToList(),
            p.Lotes.Select(ToLoteDTO).ToList(),
            p.PreciosUnidad.Select(x => new ProductoPrecioUnidadDTO(x.Id, x.IdProducto, x.IdUnidadMedida, x.Factor, x.PrecioVenta)).ToList(),
            p.PreciosAlmacen.Select(x => new ProductoPrecioAlmacenDTO(x.Id, x.IdProducto, x.IdAlmacen, x.PrecioVenta)).ToList(),
            p.Componentes.Select(x => new ProductoComponenteDTO(x.Id, x.IdProducto, x.IdComponente, x.Cantidad)).ToList(),
            p.VarianteValores.Select(x => new ProductoVarianteValorDTO(x.Id, x.IdProducto, x.IdVarianteValor)).ToList(),
            p.IdAlmacen);

    private static ProductoLoteDTO ToLoteDTO(ProductoLote l) =>
        new(l.Id, l.IdProducto, l.IdAlmacen, l.CodigoLote, l.FechaVencimiento, l.Cantidad, l.Activo);

    private async Task ValidarCodigoInternoAsync(int id, string? codigo, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(codigo)) return;
        var c = codigo.Trim();
        var existe = await funcionesBd.EscalarAsync<int>(
            $"SELECT count(*)::int AS \"Value\" FROM producto WHERE upper(trim(codigo_interno)) = upper({c}) AND fecha_eliminacion IS NULL AND id_producto <> {id}", ct);
        if (existe > 0)
            throw new ArgumentException($"Ya existe un producto con el código interno {c}.");
    }
}
