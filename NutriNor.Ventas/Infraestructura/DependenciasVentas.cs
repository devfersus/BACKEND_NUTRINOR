using Microsoft.Extensions.DependencyInjection;
using NutriNor.Ventas.Catalogos_.Web.Aplicacion.CasosUso;
using NutriNor.Ventas.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Ventas.Catalogos_.Web.Dominio.Interface;
using NutriNor.Ventas.Catalogos_.Web.Infraestructura.Adaptador;
using NutriNor.Ventas.Proforma_.Web.Aplicacion.CasosUso;
using NutriNor.Ventas.Proforma_.Web.Aplicacion.Ports;
using NutriNor.Ventas.Proforma_.Web.Dominio.Interface;
using NutriNor.Ventas.Proforma_.Web.Infraestructura.Adaptador;
using NutriNor.Ventas.Reporte_.Web.Aplicacion.CasosUso;
using NutriNor.Ventas.Reporte_.Web.Aplicacion.Ports;
using NutriNor.Ventas.Reporte_.Web.Dominio.Interface;
using NutriNor.Ventas.Reporte_.Web.Infraestructura.Adaptador;
using NutriNor.Ventas.Venta_.Web.Aplicacion.CasosUso;
using NutriNor.Ventas.Venta_.Web.Aplicacion.Ports;
using NutriNor.Ventas.Venta_.Web.Dominio.Interface;
using NutriNor.Ventas.Venta_.Web.Infraestructura.Adaptador;

namespace NutriNor.Ventas.Infraestructura;

public static class DependenciasVentas
{
    /// <summary>
    /// Registra todos los servicios del módulo Ventas en el contenedor DI.
    /// Llamar desde Program.cs: builder.Services.AgregarVentas();
    /// </summary>
    public static IServiceCollection AgregarVentas(this IServiceCollection services)
    {
        // ── Catálogos Ventas ──────────────────────────────────────────────
        services.AddScoped<ICatalogosVentasRepositorio,  CatalogosVentasRepositorioEfCore>();
        services.AddScoped<ICatalogosVentasCasoUso,      CatalogosVentasServicioAplicacion>();

        // ── Venta ─────────────────────────────────────────────────────────
        services.AddScoped<IVentaRepositorio, VentaRepositorioEfCore>();
        services.AddScoped<IVentaCasoUso,     VentaServicioAplicacion>();

        // ── Proforma ──────────────────────────────────────────────────────
        services.AddScoped<IProformaRepositorio, ProformaRepositorioEfCore>();
        services.AddScoped<IProformaCasoUso,     ProformaServicioAplicacion>();

        // ── Reportes ──────────────────────────────────────────────────────
        services.AddScoped<IReporteRepositorio, ReporteRepositorioSql>();
        services.AddScoped<IReporteCasoUso,     ReporteServicioAplicacion>();

        return services;
    }
}
