using NutriNor.Compartido.Importacion;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Entidad;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Interface;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Interface;
using NutriNor.Inventario.Descuento_.Web.Dominio.Entidad;
using NutriNor.Inventario.Descuento_.Web.Dominio.Interface;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;
using NutriNor.Inventario.Producto_.Web.Dominio.Interface;
using static NutriNor.Compartido.Importacion.LectorCeldas;
using static NutriNor.Inventario.Importacion_.Web.Aplicacion.CasosUso.BuscadorInventario;

namespace NutriNor.Inventario.Importacion_.Web.Aplicacion.CasosUso;

public class ImportarInventarioServicioAplicacion(
    IProductoRepositorio productos,
    ICatalogoInventarioRepositorio catalogos,
    IDescuentoRepositorio descuentos,
    IBonificacionRepositorio bonificaciones) : IImportarInventarioCasoUso
{
    /// <summary>Lo que se sabe de una fila después de interpretarla.</summary>
    /// <param name="Existe">Mensaje cuando el registro ya está en el sistema.</param>
    /// <param name="Crear">Se invoca solo si la fila es nueva y no tiene errores.</param>
    /// <param name="Detalle">Cómo se interpretó la fila, para que el usuario lo compruebe antes de guardar.</param>
    private record Lectura<T>(string? Titulo, string? Existe, Func<T> Crear, string? Detalle = null);

    private static async Task<ResultadoImportacionDTO> EjecutarAsync<TFila, T>(
        ImportarDTO<TFila> r, Func<TFila, List<string>, Lectura<T>> leer, Func<List<T>, Task> guardar)
        where TFila : IFilaImportada
    {
        ValidarCantidadFilas(r);

        var nuevos     = new List<T>();
        var resultados = new List<ResultadoFilaDTO>();
        foreach (var fila in r.Filas)
        {
            var errores = new List<string>();
            var lectura = leer(fila, errores);
            if (lectura.Existe is not null)
                resultados.Add(new(fila.Fila, lectura.Titulo, "EXISTE", lectura.Existe));
            else if (errores.Count > 0)
                resultados.Add(new(fila.Fila, lectura.Titulo, "ERROR", string.Join(". ", errores) + "."));
            else
            {
                nuevos.Add(lectura.Crear());
                resultados.Add(new(fila.Fila, lectura.Titulo, "NUEVO", lectura.Detalle));
            }
        }

        if (!r.SoloValidar && nuevos.Count > 0) await guardar(nuevos);
        return new(r.SoloValidar ? 0 : nuevos.Count, resultados);
    }

    /// <summary>Detecta valores que se repiten dentro del mismo archivo.</summary>
    private sealed class Repetidos(string campo)
    {
        private readonly Dictionary<string, int> _vistos = [];

        public void Revisar(string? valor, int fila, List<string> errores)
        {
            if (valor is null || _vistos.TryAdd(SinTildes(valor), fila)) return;
            errores.Add($"{campo} se repite en la fila {_vistos[SinTildes(valor)]}");
        }
    }

    private static string YaRegistrado(string nombre, bool activo) =>
        $"Ya está registrado como {nombre}{(activo ? "" : " (inactivo)")}.";

    // ── Productos ────────────────────────────────────────────────────────
    public async Task<ResultadoImportacionDTO> ImportarProductosAsync(ImportarDTO<FilaProductoDTO> r, CancellationToken ct = default)
    {
        var categorias = await catalogos.ListarCategoriasAsync(true, ct);
        var unidades   = await catalogos.ListarUnidadesMedidaAsync(true, ct);
        var almacenes  = await catalogos.ListarAlmacenesAsync(true, ct);
        var existentes = await productos.ListarTodosAsync(ct);

        // El código de barras es único incluso entre los inactivos; lo demás, solo entre activos
        var activos   = existentes.Where(p => p.FechaEliminacion is null).ToList();
        var porCodigo = Indice(activos, p => p.CodigoInterno);
        var porNombre = Indice(activos, p => p.Descripcion);
        var porBarra  = Indice(existentes, p => p.CodigoBarra);
        var codigos   = new Repetidos("El código interno");
        var barras    = new Repetidos("El código de barras");
        var nombres   = new Repetidos("La descripción");

        return await EjecutarAsync(r, (f, errores) =>
        {
            var descripcion = Texto(f.Descripcion, "la descripción", 200, true, errores);
            var codigo      = Texto(f.CodigoInterno, "el código interno", 30, false, errores);
            var barra       = Texto(f.CodigoBarra, "el código de barras", 20, false, errores);
            var existente   = Buscar(porCodigo, codigo) ?? Buscar(porBarra, barra) ?? Buscar(porNombre, descripcion);

            var categoria   = Limpiar(f.Categoria) is { } c ? BuscarCategoria(categorias, c, errores) : null;
            var idUnidad    = BuscarUnidad(unidades, f.Unidad, errores);
            var venta       = Numero(f.PrecioVenta, "el precio de venta", true, errores);
            var compra      = Numero(f.PrecioCompra, "el precio de compra", false, errores);
            var stockMinimo = Numero(f.StockMinimo, "el stock mínimo", false, errores);
            var almacen     = Limpiar(f.Almacen) is { } a ? BuscarAlmacen(almacenes, a, errores) : null;
            if (existente is null)
            {
                codigos.Revisar(codigo, f.Fila, errores);
                barras.Revisar(barra, f.Fila, errores);
                nombres.Revisar(descripcion, f.Fila, errores);
            }

            // Mismos valores por defecto que el formulario: bien, afecto a IGV
            return new Lectura<Producto>(descripcion,
                existente is null ? null : YaRegistrado(existente.Descripcion, existente.FechaEliminacion is null),
                () => Producto.Registrar(descripcion!, 1, categoria?.Id, idUnidad, barra, codigo, null,
                    venta, compra, 0, stockMinimo, null, 1, false, almacen?.Id));
        }, nuevos => productos.AgregarVariosAsync(nuevos, ct));
    }

    private static Dictionary<string, Producto> Indice(IEnumerable<Producto> lista, Func<Producto, string?> valor) =>
        lista.Where(p => !string.IsNullOrWhiteSpace(valor(p)))
             .GroupBy(p => SinTildes(valor(p)!))
             .ToDictionary(g => g.Key, g => g.First());

    private static Producto? Buscar(Dictionary<string, Producto> indice, string? valor) =>
        valor is null ? null : indice.GetValueOrDefault(SinTildes(valor));

    // ── Categorías ───────────────────────────────────────────────────────
    public async Task<ResultadoImportacionDTO> ImportarCategoriasAsync(ImportarDTO<FilaCategoriaDTO> r, CancellationToken ct = default)
    {
        var existentes = await catalogos.ListarCategoriasAsync(false, ct);
        var nombres    = new Repetidos("La descripción");

        return await EjecutarAsync(r, (f, errores) =>
        {
            var descripcion = Texto(f.Descripcion, "la descripción", 80, true, errores);
            var existente   = existentes.FirstOrDefault(c => Igual(c.Descripcion, descripcion));
            nombres.Revisar(descripcion, f.Fila, errores);
            return new Lectura<Categoria>(descripcion,
                existente is null ? null : YaRegistrado(existente.Descripcion, existente.Activo),
                () => Categoria.Registrar(descripcion!));
        }, nuevas => catalogos.AgregarVariosAsync(nuevas, ct));
    }

    // ── Almacenes ────────────────────────────────────────────────────────
    public async Task<ResultadoImportacionDTO> ImportarAlmacenesAsync(ImportarDTO<FilaAlmacenDTO> r, CancellationToken ct = default)
    {
        var existentes = await catalogos.ListarAlmacenesAsync(false, ct);
        var nombres    = new Repetidos("El nombre");

        return await EjecutarAsync(r, (f, errores) =>
        {
            var nombre    = Texto(f.Nombre, "el nombre", 80, true, errores);
            var ubicacion = Texto(f.Ubicacion, "la ubicación", 200, false, errores);
            var existente = existentes.FirstOrDefault(a => Igual(a.Nombre, nombre));
            nombres.Revisar(nombre, f.Fila, errores);
            return new Lectura<Almacen>(nombre,
                existente is null ? null : YaRegistrado(existente.Nombre, existente.Activo),
                () => Almacen.Registrar(nombre!, ubicacion));
        }, nuevos => catalogos.AgregarVariosAsync(nuevos, ct));
    }

    // ── Unidades de medida ───────────────────────────────────────────────
    public async Task<ResultadoImportacionDTO> ImportarUnidadesMedidaAsync(ImportarDTO<FilaUnidadMedidaDTO> r, CancellationToken ct = default)
    {
        var existentes = await catalogos.ListarUnidadesMedidaAsync(false, ct);
        var sunat      = await catalogos.ListarUnidadesSunatAsync(ct);
        var nombres    = new Repetidos("La unidad");

        return await EjecutarAsync(r, (f, errores) =>
        {
            var nombre      = Texto(f.Nombre, "el nombre", 50, true, errores);
            var abreviatura = Texto(f.Abreviatura, "la abreviatura", 5, true, errores);
            var codigo      = Limpiar(f.CodigoSunat);
            // La base exige el código SUNAT
            if (codigo is null) errores.Add("Falta el código SUNAT");
            else if (!sunat.Any(s => Igual(s.Id, codigo))) errores.Add($"No existe el código SUNAT {codigo}");

            // Puede haber dos SACO con distinta abreviatura: es la misma unidad solo si coinciden ambas
            var existente = existentes.FirstOrDefault(u => Igual(u.Nombre, nombre) && Igual(u.Abreviatura, abreviatura));
            var titulo    = abreviatura is null ? nombre : $"{nombre} ({abreviatura})";
            if (nombre is not null && abreviatura is not null) nombres.Revisar(titulo, f.Fila, errores);
            return new Lectura<UnidadMedida>(titulo,
                existente is null ? null : YaRegistrado(NombreUnidad(existente), existente.Activo),
                () => UnidadMedida.Registrar(nombre!, abreviatura!, codigo));
        }, nuevas => catalogos.AgregarVariosAsync(nuevas, ct));
    }

    // ── Descuentos ───────────────────────────────────────────────────────
    public async Task<ResultadoImportacionDTO> ImportarDescuentosAsync(ImportarDTO<FilaDescuentoDTO> r, CancellationToken ct = default)
    {
        var alcances   = await CargarAlcancesAsync(ct);
        // Un descuento no tiene nombre: es el mismo si coinciden tipo, valor, fechas y alcance
        var existentes = (await descuentos.ListarTodosAsync(ct))
            .Select(d => Firma(d.TipoValor, d.Valor, d.FechaDesde, d.FechaHasta, d.AplicarA,
                d.AplicarA == 'P' ? d.Productos.Select(p => p.IdProducto) : d.Categorias.Select(c => c.IdCategoria)))
            .ToHashSet();
        var iguales    = new Repetidos("El mismo descuento");

        return await EjecutarAsync(r, (f, errores) =>
        {
            var tipo    = Opcion(f.Tipo, "el tipo", errores, ('P', ["Porcentaje", "Porcentaje (%)", "%"]), ('M', ["Monto", "Monto (S/)", "S/"]));
            var valor   = NumeroPositivo(f.Valor, "el valor", errores);
            if (tipo == 'P') RevisarPorcentaje(valor, errores);
            var (desde, hasta) = Vigencia(f.FechaDesde, f.FechaHasta, errores);
            var limite  = LimiteUso(f.LimiteUso, errores);
            var alcance = LeerAlcance(alcances, f.AplicaA, f.Detalle, errores);

            var firma   = errores.Count > 0 ? null : Firma(tipo!.Value, valor, desde, hasta, alcance.AplicarA, alcance.Ids);
            iguales.Revisar(firma, f.Fila, errores);

            return new Lectura<Descuento>(Limpiar($"{f.Tipo} {f.Valor} - {f.Detalle}"),
                firma is not null && existentes.Contains(firma) ? "Ya hay un descuento igual registrado." : null,
                () =>
                {
                    var d = Descuento.Registrar(tipo!.Value, valor, desde, hasta, limite, alcance.AplicarA);
                    foreach (var id in alcance.Ids)
                        if (alcance.AplicarA == 'P') d.Productos.Add(DescuentoProducto.Crear(0, id));
                        else d.Categorias.Add(DescuentoCategoria.Crear(0, id));
                    return d;
                },
                $"{Importe(valor, tipo == 'P')} {TextoVigencia(desde, hasta)}.");
        }, nuevos => descuentos.AgregarVariosAsync(nuevos, ct));
    }

    private static string Firma(char tipo, decimal valor, DateOnly desde, DateOnly hasta, char aplicarA, IEnumerable<int> ids) =>
        FormattableString.Invariant($"{tipo}|{valor:0.####}|{desde:yyyyMMdd}|{hasta:yyyyMMdd}|{aplicarA}|{string.Join(",", ids.Order())}");

    // ── Bonificaciones ───────────────────────────────────────────────────
    public async Task<ResultadoImportacionDTO> ImportarBonificacionesAsync(ImportarDTO<FilaBonificacionDTO> r, CancellationToken ct = default)
    {
        var alcances   = await CargarAlcancesAsync(ct);
        var unidades   = await catalogos.ListarUnidadesMedidaAsync(true, ct);
        var existentes = await bonificaciones.ListarTodasAsync(ct);
        var nombres    = new Repetidos("El nombre");

        return await EjecutarAsync(r, (f, errores) =>
        {
            var nombre = Texto(f.Nombre, "el nombre", 120, true, errores);
            var tipo   = Opcion(f.Tipo, "el tipo", errores, ('P', ["Producto gratis", "Producto"]), ('M', ["Rebate monetario", "Rebate", "Monto"]));

            Producto? regalo = null;
            decimal   cantidad = 0, valor = 0;
            var       esPorcentaje = false;
            if (tipo == 'P')
            {
                if (Limpiar(f.ProductoBonificar) is { } texto) regalo = BuscarProducto(alcances.Productos, texto, errores);
                else errores.Add("Falta el producto a bonificar");
                cantidad = NumeroPositivo(f.CantidadBonificacion, "la cantidad a bonificar", errores);
            }
            else if (tipo == 'M')
            {
                valor        = NumeroPositivo(f.Valor, "el valor", errores);
                esPorcentaje = Opcion(f.EsPorcentaje, "el dato «es porcentaje»", errores, (true, ["Sí", "S"]), (false, ["No", "N"])) ?? false;
                if (esPorcentaje) RevisarPorcentaje(valor, errores);
            }

            var minima    = NumeroPositivo(f.CantidadMinima, "la cantidad mínima", errores);
            var idUnidad  = BuscarUnidad(unidades, f.Unidad, errores);
            var (desde, hasta) = Vigencia(f.FechaDesde, f.FechaHasta, errores);
            var limite    = LimiteUso(f.LimiteUso, errores);
            var alcance   = LeerAlcance(alcances, f.AplicaA, f.Detalle, errores);
            var existente = existentes.FirstOrDefault(b => Igual(b.Nombre, nombre));
            nombres.Revisar(nombre, f.Fila, errores);

            return new Lectura<Bonificacion>(nombre,
                existente is null ? null : YaRegistrado(existente.Nombre, existente.Activo),
                () =>
                {
                    var b = Bonificacion.Registrar(nombre!, tipo!.Value, regalo?.Id, cantidad, valor, esPorcentaje,
                        minima, idUnidad, desde, hasta, limite, alcance.AplicarA);
                    foreach (var id in alcance.Ids)
                        if (alcance.AplicarA == 'P') b.Productos.Add(BonificacionProducto.Crear(0, id));
                        else b.Categorias.Add(BonificacionCategoria.Crear(0, id));
                    return b;
                },
                FormattableString.Invariant($"{(tipo == 'P' ? $"{cantidad:0.####} {regalo?.Descripcion}" : Importe(valor, esPorcentaje))} {TextoVigencia(desde, hasta)}."));
        }, nuevas => bonificaciones.AgregarVariosAsync(nuevas, ct));
    }

    // ── Comunes a descuentos y bonificaciones ────────────────────────────
    private record Alcances(List<Producto> Productos, List<Categoria> Categorias);

    private async Task<Alcances> CargarAlcancesAsync(CancellationToken ct) => new(
        (await productos.ListarTodosAsync(ct)).Where(p => p.FechaEliminacion is null).ToList(),
        await catalogos.ListarCategoriasAsync(true, ct));

    private static (char AplicarA, List<int> Ids) LeerAlcance(Alcances a, string? aplicaA, string? detalle, List<string> errores)
    {
        var tipo  = Opcion(aplicaA, "el dato «aplica a»", errores, ('P', ["Productos", "Producto"]), ('C', ["Categorías", "Categoría"]));
        var ids   = new List<int>();
        var lista = (detalle ?? "").Split(';', '\n').Select(Limpiar).OfType<string>().ToList();
        if (lista.Count == 0) errores.Add("Faltan los productos o categorías");
        if (tipo is null) return (' ', ids);

        foreach (var t in lista)
        {
            var id = tipo == 'P' ? BuscarProducto(a.Productos, t, errores)?.Id : BuscarCategoria(a.Categorias, t, errores)?.Id;
            if (id is not null && !ids.Contains(id.Value)) ids.Add(id.Value);
        }
        return (tipo.Value, ids);
    }

    private static (DateOnly Desde, DateOnly Hasta) Vigencia(string? desde, string? hasta, List<string> errores)
    {
        var antes = errores.Count;
        var d = Fecha(desde, "la fecha desde", errores);
        var h = Fecha(hasta, "la fecha hasta", errores);
        if (errores.Count == antes && h < d) errores.Add("La fecha hasta es anterior a la fecha desde");
        return (d, h);
    }

    /// <summary>Excel guarda una celda con formato 15% como 0.15: se avisa para no registrar 0.15 %.</summary>
    private static void RevisarPorcentaje(decimal valor, List<string> errores)
    {
        if (valor > 100) errores.Add("El porcentaje no puede superar 100");
        else if (valor is > 0 and < 1) errores.Add("El porcentaje es menor a 1: para 15% escriba 15, sin formato de porcentaje");
    }

    private static string Importe(decimal valor, bool porcentaje) =>
        porcentaje ? FormattableString.Invariant($"{valor:0.####}%") : FormattableString.Invariant($"S/ {valor:0.00##}");

    private static string TextoVigencia(DateOnly desde, DateOnly hasta) =>
        FormattableString.Invariant($"del {desde:dd'/'MM'/'yyyy} al {hasta:dd'/'MM'/'yyyy}");
}
