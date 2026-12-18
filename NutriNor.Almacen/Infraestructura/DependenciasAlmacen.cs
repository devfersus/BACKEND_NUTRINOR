using Microsoft.Extensions.DependencyInjection;
using NutriNor.Almacen.Catalogos_.Web.Aplicacion.CasosUso;
using NutriNor.Almacen.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Almacen.Catalogos_.Web.Dominio.Interface;
using NutriNor.Almacen.Catalogos_.Web.Infraestructura.Adaptador;
using NutriNor.Almacen.Importacion_.Web.Aplicacion.CasosUso;
using NutriNor.Almacen.Importacion_.Web.Aplicacion.Ports;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.CasosUso;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Interface;
using NutriNor.Almacen.MovimientoInventario_.Web.Infraestructura.Adaptador;
using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.CasosUso;
using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.Ports;
using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Interface;
using NutriNor.Almacen.SolicitudTraslado_.Web.Infraestructura.Adaptador;
using NutriNor.Almacen.TomaInventario_.Web.Aplicacion.CasosUso;
using NutriNor.Almacen.TomaInventario_.Web.Aplicacion.Ports;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Interface;
using NutriNor.Almacen.TomaInventario_.Web.Infraestructura.Adaptador;

namespace NutriNor.Almacen.Infraestructura;

public static class DependenciasAlmacen
{
    /// <summary>
    /// Registra todos los servicios del módulo Almacen en el contenedor DI.
    /// Llamar desde Program.cs: builder.Services.AgregarAlmacen();
    /// </summary>
    public static IServiceCollection AgregarAlmacen(this IServiceCollection services)
    {
        // ── Catálogos Almacén ─────────────────────────────────────────────
        services.AddScoped<ICatalogosAlmacenRepositorio, CatalogosAlmacenRepositorioEfCore>();
        services.AddScoped<ICatalogosAlmacenCasoUso,     CatalogosAlmacenServicioAplicacion>();

        // ── Movimiento Inventario ─────────────────────────────────────────
        services.AddScoped<IMovimientoInventarioRepositorio, MovimientoInventarioRepositorioEfCore>();
        services.AddScoped<IConversorUnidades,               ConversorUnidades>();
        services.AddScoped<IMovimientoInventarioCasoUso,     MovimientoInventarioServicioAplicacion>();

        // ── Solicitud Traslado ────────────────────────────────────────────
        services.AddScoped<ISolicitudTrasladoRepositorio, SolicitudTrasladoRepositorioEfCore>();
        services.AddScoped<ISolicitudTrasladoCasoUso,     SolicitudTrasladoServicioAplicacion>();

        // ── Toma Inventario ───────────────────────────────────────────────
        services.AddScoped<ITomaInventarioRepositorio, TomaInventarioRepositorioEfCore>();
        services.AddScoped<ITomaInventarioCasoUso,     TomaInventarioServicioAplicacion>();

        // ── Carga desde Excel ─────────────────────────────────────────────
        services.AddScoped<IImportarAlmacenCasoUso, ImportarAlmacenServicioAplicacion>();

        return services;
    }
}
