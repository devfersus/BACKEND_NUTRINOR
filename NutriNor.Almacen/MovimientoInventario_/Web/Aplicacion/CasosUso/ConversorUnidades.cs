using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Excepciones;
using NutriNor.Compartido.Comun;

namespace NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.CasosUso;

public class ConversorUnidades(IFuncionesBd funcionesBd) : IConversorUnidades
{
    private sealed record Equivalencia(string Producto, string UnidadProducto, string Unidad, decimal? Factor);

    public async Task<decimal> FactorAsync(int idProducto, int idUnidadMedida, CancellationToken ct = default)
    {
        // Mismo criterio que fn_factor_unidad, pero sin equivalencia registrada devuelve NULL en vez de 1
        var e = (await funcionesBd.ListaAsync<Equivalencia>($"""
            SELECT p.descripcion AS producto, b.descripcion || ' (' || b.prefijo || ')' AS unidad_producto,
                   u.descripcion || ' (' || u.prefijo || ')' AS unidad,
                   CASE WHEN p.id_unidad_medida = u.id_unidad_medida THEN 1
                        WHEN u.id_unidad_padre  = p.id_unidad_medida THEN u.cantidad
                        ELSE (SELECT x.cantidad FROM producto_precio_unidad x
                              WHERE x.id_producto = p.id_producto AND x.id_unidad_medida = u.id_unidad_medida
                                AND x.id_almacen IS NULL) END AS factor
            FROM producto p JOIN unidad_medida b ON b.id_unidad_medida = p.id_unidad_medida, unidad_medida u
            WHERE p.id_producto = {idProducto} AND u.id_unidad_medida = {idUnidadMedida}
            """, ct)).FirstOrDefault()
            ?? throw new MovimientoInventarioExcepcionDominio("El producto o la unidad de medida no existe.");

        return e.Factor ?? throw new MovimientoInventarioExcepcionDominio(
            $"{e.Producto} se maneja en {e.UnidadProducto} y no hay equivalencia con {e.Unidad}. Elija {e.UnidadProducto}.");
    }
}
