using Microsoft.Extensions.DependencyInjection;
using NutriNor.Bancos.Catalogos_.Web.Aplicacion.CasosUso;
using NutriNor.Bancos.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Bancos.Catalogos_.Web.Dominio.Interface;
using NutriNor.Bancos.Catalogos_.Web.Infraestructura.Adaptador;
using NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.CasosUso;
using NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.Ports;
using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Interface;
using NutriNor.Bancos.CuentaFinanciera_.Web.Infraestructura.Adaptador;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.CasosUso;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.Ports;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Interface;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Infraestructura.Adaptador;

namespace NutriNor.Bancos.Infraestructura;

public static class DependenciasBancos
{
    /// <summary>
    /// Registra todos los servicios del módulo Bancos en el contenedor DI.
    /// Llamar desde Program.cs: builder.Services.AgregarBancos();
    /// </summary>
    public static IServiceCollection AgregarBancos(this IServiceCollection services)
    {
        // ── Catálogos ────────────────────────────────────────────────────
        services.AddScoped<ICatalogoBancosRepositorio, CatalogoBancosRepositorioEfCore>();
        services.AddScoped<ICatalogoBancosCasoUso,     CatalogoBancosServicioAplicacion>();

        // ── CuentaFinanciera ─────────────────────────────────────────────
        services.AddScoped<ICuentaFinancieraRepositorio, CuentaFinancieraRepositorioEfCore>();
        services.AddScoped<ICuentaFinancieraCasoUso,     CuentaFinancieraServicioAplicacion>();

        // ── MovimientoFinanciero ─────────────────────────────────────────
        services.AddScoped<IMovimientoFinancieroRepositorio, MovimientoFinancieroRepositorioEfCore>();
        services.AddScoped<IMovimientoFinancieroCasoUso,     MovimientoFinancieroServicioAplicacion>();

        return services;
    }
}
