using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace NutriNor.Compartido.Infraestructura;

/// <summary>
/// Extensión de IServiceCollection para registrar el DbContext compartido.
/// Se llama una sola vez desde Program.cs.
/// </summary>
public static class DependenciasCompartido
{
    public static IServiceCollection AgregarDbContextNutriNor(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddSingleton<AuditoriaInterceptor>();
        services.AddDbContext<NutriNorDbContext>((sp, opt) =>
            opt.UseNpgsql(connectionString)
               .UseSnakeCaseNamingConvention()
               .AddInterceptors(sp.GetRequiredService<AuditoriaInterceptor>()));

        services.AddScoped<NutriNor.Compartido.Comun.IFuncionesBd, FuncionesBdEfCore>();

        return services;
    }
}
