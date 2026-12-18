using Microsoft.Extensions.DependencyInjection;
using NutriNor.Inventario.Bonificacion_.Web.Aplicacion.CasosUso;
using NutriNor.Inventario.Bonificacion_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Interface;
using NutriNor.Inventario.Bonificacion_.Web.Infraestructura.Adaptador;
using NutriNor.Inventario.Catalogos_.Web.Aplicacion.CasosUso;
using NutriNor.Inventario.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Interface;
using NutriNor.Inventario.Catalogos_.Web.Infraestructura.Adaptador;
using NutriNor.Inventario.Descuento_.Web.Aplicacion.CasosUso;
using NutriNor.Inventario.Descuento_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Descuento_.Web.Dominio.Interface;
using NutriNor.Inventario.Descuento_.Web.Infraestructura.Adaptador;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.CasosUso;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Kardex_.Web.Aplicacion.CasosUso;
using NutriNor.Inventario.Kardex_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Kardex_.Web.Dominio.Interface;
using NutriNor.Inventario.Kardex_.Web.Infraestructura.Adaptador;
using NutriNor.Inventario.Producto_.Web.Aplicacion.CasosUso;
using NutriNor.Inventario.Producto_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Producto_.Web.Dominio.Interface;
using NutriNor.Inventario.Producto_.Web.Infraestructura.Adaptador;

namespace NutriNor.Inventario.Infraestructura;

public static class DependenciasInventario
{
    /// <summary>
    /// Registra todos los servicios del módulo Inventario en el contenedor DI.
    /// Llamar desde Program.cs: builder.Services.AgregarInventario();
    /// </summary>
    public static IServiceCollection AgregarInventario(this IServiceCollection services)
    {
        // ── Catálogos ─────────────────────────────────────────────────────
        services.AddScoped<ICatalogoInventarioRepositorio, CatalogoInventarioRepositorioEfCore>();
        services.AddScoped<ICatalogoInventarioCasoUso,     CatalogoInventarioServicioAplicacion>();

        // ── Producto ──────────────────────────────────────────────────────
        services.AddScoped<IProductoRepositorio, ProductoRepositorioEfCore>();
        services.AddScoped<IProductoCasoUso,     ProductoServicioAplicacion>();

        // ── Kardex ────────────────────────────────────────────────────────
        services.AddScoped<IKardexRepositorio, KardexRepositorioEfCore>();
        services.AddScoped<IKardexCasoUso,     KardexServicioAplicacion>();

        // ── Descuento ─────────────────────────────────────────────────────
        services.AddScoped<IDescuentoRepositorio, DescuentoRepositorioEfCore>();
        services.AddScoped<IDescuentoCasoUso,     DescuentoServicioAplicacion>();

        // ── Bonificación ──────────────────────────────────────────────────
        services.AddScoped<IBonificacionRepositorio, BonificacionRepositorioEfCore>();
        services.AddScoped<IBonificacionCasoUso,     BonificacionServicioAplicacion>();

        // ── Cargas desde Excel ────────────────────────────────────────────
        services.AddScoped<IImportarInventarioCasoUso, ImportarInventarioServicioAplicacion>();

        return services;
    }
}
