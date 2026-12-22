using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using NutriNor.Compartido.Comun;

namespace NutriNor.Api.Actividad_;

public class FiltroActividad : FiltroPaginado
{
    public DateOnly? Desde     { get; set; }
    public DateOnly? Hasta     { get; set; }
    public int?      IdUsuario { get; set; }
    public string?   Accion    { get; set; }
}

/// <summary>Una acción del usuario, con todos los registros que cambió.</summary>
/// <param name="Otros">Cuántos registros principales más incluyó (por ejemplo, una carga desde Excel).</param>
public record ActividadDTO(
    long Id, DateTime Fecha, string Usuario, string Accion, string Registro, string? Referencia, int Otros,
    List<CambioRegistroDTO> Cambios);

public record CambioRegistroDTO(string Registro, string? Referencia, string Accion, List<CambioCampoDTO> Campos);
public record CambioCampoDTO(string Campo, string? Antes, string? Despues);

/// <summary>
/// Lee la tabla "auditoria" (la llenan los triggers fn_auditar) y la presenta agrupada por acción:
/// una venta con diez productos es una sola fila con su detalle.
/// </summary>
public class ActividadConsulta(IFuncionesBd bd)
{
    private const int MaximoRegistros = 200;  // por acción; una carga masiva puede tener miles

    private record Principal(long Id, string Peticion, int Total);
    private record Fila(
        long Id, string Peticion, DateTime Fecha, string? Usuario, string Accion, string Tabla, short Nivel,
        long? IdRegistro, string? Referencia, string? Antes, string? Despues);
    private record Nombre(string Clave, long Id, string? Texto);
    private record Conteo(string Peticion, int Otros);

    public async Task<RespuestaPaginada<ActividadDTO>> ListarAsync(FiltroActividad f, CancellationToken ct)
    {
        var hoy      = DateOnly.FromDateTime(DateTime.Now);
        var desde    = f.Desde ?? hoy;
        var hasta    = f.Hasta ?? hoy;
        var busqueda = string.IsNullOrWhiteSpace(f.Busqueda) ? null : f.Busqueda.Trim();
        var accion   = string.IsNullOrWhiteSpace(f.Accion) ? null : f.Accion;

        // El registro principal de cada acción es el primero de menor nivel
        var principales = await bd.ListaAsync<Principal>($"""
            WITH principal AS (
                SELECT DISTINCT ON (peticion) id_auditoria, peticion, id_usuario, accion
                FROM auditoria
                WHERE fecha >= ({desde}::date)::timestamp AT TIME ZONE 'America/Lima'
                  AND fecha <  ({hasta}::date + 1)::timestamp AT TIME ZONE 'America/Lima'
                ORDER BY peticion, nivel, id_auditoria
            )
            SELECT id_auditoria AS id, peticion, (COUNT(*) OVER ())::int AS total
            FROM principal p
            WHERE ({f.IdUsuario}::int IS NULL OR id_usuario = {f.IdUsuario})
              AND ({accion}::text IS NULL OR accion = {accion})
              AND ({busqueda}::text IS NULL OR EXISTS (
                    SELECT 1 FROM auditoria a WHERE a.peticion = p.peticion
                       AND strpos(lower(a.referencia), lower({busqueda})) > 0))
            ORDER BY id_auditoria DESC
            LIMIT {f.TamanoPagina} OFFSET {f.Saltar}
            """, ct);

        if (principales.Count == 0)
            return RespuestaPaginada<ActividadDTO>.Crear([], 0, f.Pagina, f.TamanoPagina);

        var peticiones = principales.Select(p => p.Peticion).ToArray();
        var filas = await bd.ListaAsync<Fila>($"""
            SELECT id_auditoria AS id, peticion, fecha, usuario, accion, tabla, nivel, id_registro, referencia,
                   antes::text AS antes, despues::text AS despues
            FROM (SELECT *, ROW_NUMBER() OVER (PARTITION BY peticion ORDER BY nivel, id_auditoria) AS n
                  FROM auditoria WHERE peticion = ANY({peticiones})) a
            WHERE n <= {MaximoRegistros}
            ORDER BY id_auditoria
            """, ct);
        var otros = (await bd.ListaAsync<Conteo>($"""
            SELECT peticion, (COUNT(DISTINCT (tabla, id_registro)) - 1)::int AS otros
            FROM auditoria WHERE peticion = ANY({peticiones}) AND nivel = 1 GROUP BY peticion
            """, ct)).ToDictionary(c => c.Peticion, c => c.Otros);

        var cambios = filas.GroupBy(x => x.Peticion).ToDictionary(g => g.Key, g => Unir(g.ToList()));
        var nombres = await BuscarNombresAsync(cambios.Values.SelectMany(c => c), ct);
        var porId   = filas.ToDictionary(x => x.Id);

        var items = principales.Select(p =>
        {
            var fila    = porId[p.Id];
            var propios = cambios[p.Peticion];
            // La referencia final: el número del comprobante suele asignarse después de crear la venta
            var referencia = propios.FirstOrDefault(c => c.Tabla == fila.Tabla && c.IdRegistro == fila.IdRegistro)?.Referencia
                             ?? fila.Referencia ?? (fila.IdRegistro is { } n ? $"N° {n}" : null);
            return new ActividadDTO(
                fila.Id, fila.Fecha, fila.Usuario ?? "Sin identificar", fila.Accion,
                EtiquetasActividad.Tabla(fila.Tabla), referencia, otros.GetValueOrDefault(p.Peticion),
                propios.Select(c => ADto(c, nombres)).Where(c => c.Campos.Count > 0 || c.Accion == "ELIMINO").ToList());
        }).ToList();

        return RespuestaPaginada<ActividadDTO>.Crear(items, principales[0].Total, f.Pagina, f.TamanoPagina);
    }

    // ─── Unir los cambios de un mismo registro ───────────────────

    private class Cambio
    {
        public required string Tabla { get; init; }
        public long?   IdRegistro { get; init; }
        public string? Referencia { get; set; }
        public required string Accion { get; set; }
        public Dictionary<string, (JsonElement? Antes, JsonElement? Despues)> Campos { get; } = [];
    }

    /// <summary>Un registro puede cambiar varias veces en la misma acción: queda el primer "antes" y el último "después".</summary>
    private static List<Cambio> Unir(List<Fila> filas)
    {
        var lista = new List<Cambio>();
        foreach (var grupo in filas.Where(x => x.Tabla != "acceso")
                                   .GroupBy(x => (x.Tabla, x.IdRegistro))
                                   .OrderBy(g => g.First().Nivel).ThenBy(g => g.First().Id))
        {
            var creado    = grupo.First().Accion == "CREO";
            var eliminado = grupo.Any(x => x.Accion == "ELIMINO");
            if (creado && eliminado) continue;  // temporal dentro de la misma acción

            var cambio = new Cambio
            {
                Tabla = grupo.Key.Tabla, IdRegistro = grupo.Key.IdRegistro,
                Accion = creado ? "CREO" : eliminado ? "ELIMINO" : "MODIFICO",
                Referencia = grupo.Last(x => x.Referencia is not null || x == grupo.First()).Referencia,
            };
            foreach (var fila in grupo)
            {
                var antes   = Leer(fila.Antes);
                var despues = Leer(fila.Despues);
                foreach (var campo in antes.Keys.Union(despues.Keys))
                {
                    var primero = cambio.Campos.TryGetValue(campo, out var previo) ? previo.Antes
                                : creado ? null : Valor(antes, campo);
                    cambio.Campos[campo] = (primero, Valor(despues, campo));
                }
            }
            lista.Add(cambio);
        }
        return lista;
    }

    private static Dictionary<string, JsonElement> Leer(string? json) =>
        json is null ? [] : JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;

    private static JsonElement? Valor(Dictionary<string, JsonElement> datos, string campo) =>
        datos.TryGetValue(campo, out var v) && v.ValueKind != JsonValueKind.Null ? v : null;

    // ─── Presentación ────────────────────────────────────────────

    private static CambioRegistroDTO ADto(Cambio c, Dictionary<(string, long), string?> nombres)
    {
        string? Texto(string campo, JsonElement? valor)
        {
            if (valor is not { } v) return null;
            if (EtiquetasActividad.Relaciones.TryGetValue(campo, out var relacion) && v.TryGetInt64(out var id))
                return nombres.GetValueOrDefault((relacion.Tabla, id)) ?? $"N° {id}";
            return Formatear(v);
        }

        var campos = c.Campos
            .Where(x => EtiquetasActividad.SeMuestra(c.Tabla, x.Key))
            .Select(x => new CambioCampoDTO(EtiquetasActividad.Campo(x.Key), Texto(x.Key, x.Value.Antes), Texto(x.Key, x.Value.Despues)))
            .Where(x => x.Antes != x.Despues)
            .ToList();
        return new CambioRegistroDTO(EtiquetasActividad.Tabla(c.Tabla), c.Referencia, c.Accion, campos);
    }

    private static string? Formatear(JsonElement v)
    {
        switch (v.ValueKind)
        {
            case JsonValueKind.True:   return "Sí";
            case JsonValueKind.False:  return "No";
            case JsonValueKind.Number: return v.TryGetDecimal(out var n) ? n.ToString("0.######", CultureInfo.InvariantCulture) : v.GetRawText();
            case JsonValueKind.String:
                var t = v.GetString()!;
                if (t.Length >= 19 && t[4] == '-' && t[10] == 'T'
                    && DateTime.TryParse(t, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaHora))
                    return fechaHora.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                if (DateOnly.TryParseExact(t, "yyyy-MM-dd", out var fecha))
                    return fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                return t.Length == 0 ? null : t.Length > 300 ? t[..300] + "…" : t;
            default: return v.GetRawText();
        }
    }

    /// <summary>Cambia los ids por nombres: "Cliente: 5" no le dice nada a quien lee el reporte.</summary>
    private async Task<Dictionary<(string, long), string?>> BuscarNombresAsync(IEnumerable<Cambio> cambios, CancellationToken ct)
    {
        var buscados = new Dictionary<string, (EtiquetasActividad.Relacion Relacion, HashSet<long> Ids)>();
        foreach (var (campo, valores) in cambios.SelectMany(c => c.Campos))
        {
            if (!EtiquetasActividad.Relaciones.TryGetValue(campo, out var relacion)) continue;
            if (!buscados.TryGetValue(relacion.Tabla, out var b))
                buscados[relacion.Tabla] = b = (relacion, []);
            if (valores.Antes   is { } a && a.TryGetInt64(out var idA)) b.Ids.Add(idA);
            if (valores.Despues is { } d && d.TryGetInt64(out var idD)) b.Ids.Add(idD);
        }
        if (buscados.Count == 0) return [];

        // Tabla y columnas salen de la lista fija de EtiquetasActividad; los ids van como parámetros
        var sql = string.Join("\nUNION ALL\n", buscados.Values.Select((b, i) =>
            $"SELECT '{b.Relacion.Tabla}' AS clave, {b.Relacion.Llave}::bigint AS id, ({b.Relacion.Nombre})::text AS texto " +
            $"FROM {b.Relacion.Tabla} WHERE {b.Relacion.Llave} = ANY({{{i}}})"));
        var parametros = buscados.Values.Select(b => (object)b.Ids.ToArray()).ToArray();

        return (await bd.ListaAsync<Nombre>(FormattableStringFactory.Create(sql, parametros), ct))
            .ToDictionary(n => (n.Clave, n.Id), n => n.Texto);
    }
}
