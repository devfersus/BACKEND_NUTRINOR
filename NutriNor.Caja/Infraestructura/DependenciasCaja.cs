using Microsoft.Extensions.DependencyInjection;
using NutriNor.Caja.Caja_.Web.Aplicacion.CasosUso;
using NutriNor.Caja.Caja_.Web.Aplicacion.Ports;
using NutriNor.Caja.Caja_.Web.Dominio.Interface;
using NutriNor.Caja.Caja_.Web.Infraestructura.Adaptador;

namespace NutriNor.Caja.Infraestructura;

public static class DependenciasCaja
{
    /// <summary>
    /// Registra todos los servicios del módulo Caja en el contenedor DI.
    /// Llamar desde Program.cs: builder.Services.AgregarCaja();
    /// </summary>
    public static IServiceCollection AgregarCaja(this IServiceCollection services)
    {
        // ── Caja ─────────────────────────────────────────────────────────
        services.AddScoped<ICajaRepositorio, CajaRepositorioEfCore>();
        services.AddScoped<ICajaCasoUso,     CajaServicioAplicacion>();

        return services;
    }
}
