using Microsoft.Extensions.DependencyInjection;
using NutriNor.Produccion.FormulaBalanceado_.Web.Aplicacion.CasosUso;
using NutriNor.Produccion.FormulaBalanceado_.Web.Aplicacion.Ports;
using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Interface;
using NutriNor.Produccion.FormulaBalanceado_.Web.Infraestructura.Adaptador;
using NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.CasosUso;
using NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.Ports;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Interface;
using NutriNor.Produccion.LoteProduccion_.Web.Infraestructura.Adaptador;

namespace NutriNor.Produccion.Infraestructura;

public static class DependenciasProduccion
{
    /// <summary>
    /// Registra todos los servicios del módulo Produccion en el contenedor DI.
    /// Llamar desde Program.cs: builder.Services.AgregarProduccion();
    /// </summary>
    public static IServiceCollection AgregarProduccion(this IServiceCollection services)
    {
        // ── Lotes de Producción ──────────────────────────────────────────
        services.AddScoped<ILoteProduccionRepositorio, LoteProduccionRepositorioEfCore>();
        services.AddScoped<ILoteProduccionCasoUso,     LoteProduccionServicioAplicacion>();

        // ── Fórmulas de Alimento Balanceado ──────────────────────────────
        services.AddScoped<IFormulaBalanceadoRepositorio, FormulaBalanceadoRepositorioEfCore>();
        services.AddScoped<IFormulaBalanceadoCasoUso,     FormulaBalanceadoServicioAplicacion>();

        return services;
    }
}
