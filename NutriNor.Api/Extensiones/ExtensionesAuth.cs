using NutriNor.Api.Login_.Web.Aplicacion.CasosUso;
using NutriNor.Api.Login_.Web.Aplicacion.Ports;
using NutriNor.Api.Login_.Web.Dominio.Interface;
using NutriNor.Api.Login_.Web.Infraestructura.Adaptador;
using NutriNor.Api.Servicios;

namespace NutriNor.Api.Extensiones;

public static class ExtensionesAuth
{
    public static IServiceCollection AgregarAuth(this IServiceCollection services)
    {
        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorioEfCore>();
        services.AddScoped<ILoginCasoUso,       LoginServicioAplicacion>();
        services.AddScoped<IJwtTokenGenerator,  JwtTokenGeneratorNutriNor>();
        services.AddSingleton<ITokenCache,      MemoryCacheTokenCache>();
        return services;
    }
}
