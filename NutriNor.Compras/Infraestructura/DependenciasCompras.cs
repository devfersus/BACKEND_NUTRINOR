using Microsoft.Extensions.DependencyInjection;
using NutriNor.Compras.Catalogos_.Web.Aplicacion.CasosUso;
using NutriNor.Compras.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Compras.Catalogos_.Web.Dominio.Interface;
using NutriNor.Compras.Catalogos_.Web.Infraestructura.Adaptador;
using NutriNor.Compras.Compra_.Web.Aplicacion.CasosUso;
using NutriNor.Compras.Compra_.Web.Aplicacion.Ports;
using NutriNor.Compras.Compra_.Web.Dominio.Interface;
using NutriNor.Compras.Compra_.Web.Infraestructura.Adaptador;
using NutriNor.Compras.CreditoCompra_.Web.Aplicacion.CasosUso;
using NutriNor.Compras.CreditoCompra_.Web.Aplicacion.Ports;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Interface;
using NutriNor.Compras.CreditoCompra_.Web.Infraestructura.Adaptador;
using NutriNor.Compras.OrdenCompra_.Web.Aplicacion.CasosUso;
using NutriNor.Compras.OrdenCompra_.Web.Aplicacion.Ports;
using NutriNor.Compras.OrdenCompra_.Web.Dominio.Interface;
using NutriNor.Compras.OrdenCompra_.Web.Infraestructura.Adaptador;

namespace NutriNor.Compras.Infraestructura;

public static class DependenciasCompras
{
    /// <summary>
    /// Registra todos los servicios del módulo Compras en el contenedor DI.
    /// Llamar desde Program.cs: builder.Services.AgregarCompras();
    /// </summary>
    public static IServiceCollection AgregarCompras(this IServiceCollection services)
    {
        // ── Catálogos Compras ─────────────────────────────────────────────
        services.AddScoped<ICatalogoComprasRepositorio,  CatalogoComprasRepositorioEfCore>();
        services.AddScoped<ICatalogoCasoUsoCompras,      CatalogoComprasServicioAplicacion>();

        // ── Orden de Compra ───────────────────────────────────────────────
        services.AddScoped<IOrdenCompraRepositorio, OrdenCompraRepositorioEfCore>();
        services.AddScoped<IOrdenCompraCasoUso,     OrdenCompraServicioAplicacion>();

        // ── Compra ────────────────────────────────────────────────────────
        services.AddScoped<ICompraRepositorio, CompraRepositorioEfCore>();
        services.AddScoped<ICompraCasoUso,     CompraServicioAplicacion>();

        // ── Crédito Compra ────────────────────────────────────────────────
        services.AddScoped<ICreditoCompraRepositorio, CreditoCompraRepositorioEfCore>();
        services.AddScoped<ICreditoCompraCasoUso,     CreditoCompraServicioAplicacion>();

        return services;
    }
}
