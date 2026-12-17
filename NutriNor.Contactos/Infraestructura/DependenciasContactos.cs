using Microsoft.Extensions.DependencyInjection;
using NutriNor.Contactos.Catalogos_.Web.Aplicacion.CasosUso;
using NutriNor.Contactos.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Contactos.Catalogos_.Web.Dominio.Interface;
using NutriNor.Contactos.Catalogos_.Web.Infraestructura.Adaptador;
using NutriNor.Contactos.Cliente_.Web.Aplicacion.CasosUso;
using NutriNor.Contactos.Cliente_.Web.Aplicacion.Ports;
using NutriNor.Contactos.Cliente_.Web.Dominio.Interface;
using NutriNor.Contactos.Cliente_.Web.Infraestructura.Adaptador;
using NutriNor.Contactos.Empleado_.Web.Aplicacion.CasosUso;
using NutriNor.Contactos.Empleado_.Web.Aplicacion.Ports;
using NutriNor.Contactos.Empleado_.Web.Dominio.Interface;
using NutriNor.Contactos.Empleado_.Web.Infraestructura.Adaptador;
using NutriNor.Contactos.Proveedor_.Web.Aplicacion.CasosUso;
using NutriNor.Contactos.Proveedor_.Web.Aplicacion.Ports;
using NutriNor.Contactos.Proveedor_.Web.Dominio.Interface;
using NutriNor.Contactos.Proveedor_.Web.Infraestructura.Adaptador;

namespace NutriNor.Contactos.Infraestructura;

public static class DependenciasContactos
{
    /// <summary>
    /// Registra todos los servicios del módulo Contactos en el contenedor DI.
    /// Llamar desde Program.cs: builder.Services.AgregarContactos();
    /// </summary>
    public static IServiceCollection AgregarContactos(this IServiceCollection services)
    {
        // ── Catálogos ────────────────────────────────────────────────────
        services.AddScoped<ICatalogoRepositorio, CatalogoRepositorioEfCore>();
        services.AddScoped<ICatalogoCasoUso,     CatalogoServicioAplicacion>();

        // ── Clientes ─────────────────────────────────────────────────────
        services.AddScoped<IClienteRepositorio, ClienteRepositorioEfCore>();
        services.AddScoped<IClienteCasoUso,     ClienteServicioAplicacion>();

        // ── Empleados ────────────────────────────────────────────────────
        services.AddScoped<IEmpleadoRepositorio, EmpleadoRepositorioEfCore>();
        services.AddScoped<IEmpleadoCasoUso,     EmpleadoServicioAplicacion>();

        // ── Proveedores ──────────────────────────────────────────────────
        services.AddScoped<IProveedorRepositorio, ProveedorRepositorioEfCore>();
        services.AddScoped<IProveedorCasoUso,     ProveedorServicioAplicacion>();

        return services;
    }
}
