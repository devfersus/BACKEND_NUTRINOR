using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;
using static NutriNor.Compartido.Importacion.LectorCeldas;

namespace NutriNor.Inventario.Importacion_.Web.Aplicacion.CasosUso;

/// <summary>Ubica los registros del sistema que el usuario nombra en las celdas.</summary>
internal static class BuscadorInventario
{
    public static Categoria? BuscarCategoria(List<Categoria> categorias, string nombre, List<string> errores)
    {
        var categoria = categorias.FirstOrDefault(c => Igual(c.Descripcion, nombre));
        if (categoria is null) errores.Add($"No existe la categoría {nombre}");
        return categoria;
    }

    public static Almacen? BuscarAlmacen(List<Almacen> activos, string nombre, List<string> errores)
    {
        var almacen = activos.FirstOrDefault(a => Igual(a.Nombre, nombre));
        if (almacen is null) errores.Add($"No existe el almacén {nombre}");
        return almacen;
    }

    /// <summary>Busca por código interno, código de barras o descripción. Si calza con varios, se pide aclarar.</summary>
    public static Producto? BuscarProducto(List<Producto> activos, string texto, List<string> errores)
    {
        var hallados = activos.Where(p => Igual(p.CodigoInterno, texto) || Igual(p.CodigoBarra, texto) || Igual(p.Descripcion, texto)).ToList();
        if (hallados.Count == 1) return hallados[0];
        errores.Add(hallados.Count == 0
            ? $"No existe el producto {texto}"
            : $"{texto} coincide con varios productos: {string.Join(", ", hallados.Select(p => p.Descripcion))}");
        return null;
    }

    /// <summary>
    /// Acepta "SACO (SKGM)", el nombre o la abreviatura. Hay unidades con el mismo nombre o la misma
    /// abreviatura: si el texto calza con varias se pide aclarar, nunca se elige una.
    /// </summary>
    public static int BuscarUnidad(List<UnidadMedida> unidades, string? celda, List<string> errores)
    {
        var buscada = Limpiar(celda);
        if (buscada is null) { errores.Add("Falta la unidad de medida"); return 0; }

        var halladas = unidades.Where(u => Igual(NombreUnidad(u), buscada)).ToList();
        if (halladas.Count == 0) halladas = unidades.Where(u => Igual(u.Nombre, buscada)).ToList();
        if (halladas.Count == 0) halladas = unidades.Where(u => Igual(u.Abreviatura, buscada)).ToList();

        if (halladas.Count == 1) return halladas[0].Id;
        errores.Add(halladas.Count == 0
            ? $"No existe la unidad {buscada}"
            : $"Hay varias unidades {buscada}: escriba {string.Join(" o ", halladas.Select(NombreUnidad))}");
        return 0;
    }

    public static string NombreUnidad(UnidadMedida u) => $"{u.Nombre} ({u.Abreviatura})";
}
