using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Excepciones;
using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Excepciones;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Excepciones;
using NutriNor.Api.Login_.Web.Dominio.Excepciones;
using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Excepciones;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Excepciones;
using NutriNor.Caja.Caja_.Web.Dominio.Excepciones;
using NutriNor.Compras.Compra_.Web.Dominio.Excepciones;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Excepciones;
using NutriNor.Compras.OrdenCompra_.Web.Dominio.Excepciones;
using NutriNor.Contactos.Cliente_.Web.Dominio.Excepciones;
using NutriNor.Contactos.Empleado_.Web.Dominio.Excepciones;
using NutriNor.Contactos.Proveedor_.Web.Dominio.Excepciones;
using NutriNor.Inventario.Descuento_.Web.Dominio.Excepciones;
using NutriNor.Inventario.Kardex_.Web.Dominio.Excepciones;
using NutriNor.Inventario.Producto_.Web.Dominio.Excepciones;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Excepciones;
using NutriNor.Ventas.Proforma_.Web.Dominio.Excepciones;
using NutriNor.Ventas.Venta_.Web.Dominio.Excepciones;

namespace NutriNor.Api.Middleware;

public class ManejadorExcepcionesGlobal : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext      httpContext,
        Exception        exception,
        CancellationToken cancellationToken)
    {
        switch (exception)
        {
            // ── Auth ─────────────────────────────────────────────────────
            case CredencialesInvalidasException credEx:
                return await Escribir(httpContext, 401, "No autorizado", credEx.Message, cancellationToken);

            case UsuarioNoEncontradoException usuEx:
                return await Escribir(httpContext, 404, "Usuario no encontrado", usuEx.Message, cancellationToken);

            // ── Contactos: Cliente ───────────────────────────────────────
            case ClienteNoEncontradoException cliEx:
                return await Escribir(httpContext, 404, "Cliente no encontrado", cliEx.Message, cancellationToken);

            case ClienteExcepcionDominio cliDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", cliDomEx.Message, cancellationToken);

            // ── Contactos: Empleado ──────────────────────────────────────
            case EmpleadoNoEncontradoException empEx:
                return await Escribir(httpContext, 404, "Empleado no encontrado", empEx.Message, cancellationToken);

            case EmpleadoExcepcionDominio empDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", empDomEx.Message, cancellationToken);

            // ── Contactos: Proveedor ─────────────────────────────────────
            case ProveedorNoEncontradoException provEx:
                return await Escribir(httpContext, 404, "Proveedor no encontrado", provEx.Message, cancellationToken);

            case ProveedorExcepcionDominio provDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", provDomEx.Message, cancellationToken);

            // ── Inventario: Producto ─────────────────────────────────────
            case ProductoNoEncontradoException prodEx:
                return await Escribir(httpContext, 404, "Producto no encontrado", prodEx.Message, cancellationToken);

            case ProductoExcepcionDominio prodDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", prodDomEx.Message, cancellationToken);

            // ── Inventario: Kardex ───────────────────────────────────────
            case KardexNoEncontradoException kardEx:
                return await Escribir(httpContext, 404, "Kardex no encontrado", kardEx.Message, cancellationToken);

            case KardexExcepcionDominio kardDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", kardDomEx.Message, cancellationToken);

            // ── Inventario: Descuento ────────────────────────────────────
            case DescuentoNoEncontradoException descEx:
                return await Escribir(httpContext, 404, "Descuento no encontrado", descEx.Message, cancellationToken);

            case DescuentoExcepcionDominio descDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", descDomEx.Message, cancellationToken);

            // ── Almacén: Movimiento de Inventario ────────────────────────
            case MovimientoInventarioNoEncontradoException movInvEx:
                return await Escribir(httpContext, 404, "Movimiento no encontrado", movInvEx.Message, cancellationToken);

            case MovimientoInventarioExcepcionDominio movInvDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", movInvDomEx.Message, cancellationToken);

            // ── Almacén: Solicitud de Traslado ───────────────────────────
            case SolicitudTrasladoNoEncontradaException solEx:
                return await Escribir(httpContext, 404, "Solicitud de traslado no encontrada", solEx.Message, cancellationToken);

            case SolicitudTrasladoExcepcionDominio solDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", solDomEx.Message, cancellationToken);

            // ── Almacén: Toma de Inventario ──────────────────────────────
            case TomaInventarioNoEncontradaException tomaEx:
                return await Escribir(httpContext, 404, "Toma de inventario no encontrada", tomaEx.Message, cancellationToken);

            case TomaInventarioExcepcionDominio tomaDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", tomaDomEx.Message, cancellationToken);

            // ── Ventas: Venta ────────────────────────────────────────────
            case VentaNoEncontradaException ventEx:
                return await Escribir(httpContext, 404, "Venta no encontrada", ventEx.Message, cancellationToken);

            case VentaExcepcionDominio ventDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", ventDomEx.Message, cancellationToken);

            // ── Ventas: Proforma ─────────────────────────────────────────
            case ProformaNoEncontradaException profEx:
                return await Escribir(httpContext, 404, "Proforma no encontrada", profEx.Message, cancellationToken);

            case ProformaExcepcionDominio profDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", profDomEx.Message, cancellationToken);

            // ── Compras: Compra ──────────────────────────────────────────
            case CompraNoEncontradaException compraEx:
                return await Escribir(httpContext, 404, "Compra no encontrada", compraEx.Message, cancellationToken);

            case CompraExcepcionDominio compraDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", compraDomEx.Message, cancellationToken);

            // ── Compras: Orden de Compra ─────────────────────────────────
            case OrdenCompraNoEncontradaException ordenEx:
                return await Escribir(httpContext, 404, "Orden de compra no encontrada", ordenEx.Message, cancellationToken);

            case OrdenCompraExcepcionDominio ordenDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", ordenDomEx.Message, cancellationToken);

            // ── Compras: Crédito de Compra ───────────────────────────────
            case CreditoCompraNoEncontradaException credCompraEx:
                return await Escribir(httpContext, 404, "Crédito de compra no encontrado", credCompraEx.Message, cancellationToken);

            case CreditoCompraExcepcionDominio credCompraDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", credCompraDomEx.Message, cancellationToken);

            // ── Caja ─────────────────────────────────────────────────────
            case CajaNoEncontradaException cajaEx:
                return await Escribir(httpContext, 404, "Caja no encontrada", cajaEx.Message, cancellationToken);

            case CajaExcepcionDominio cajaDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", cajaDomEx.Message, cancellationToken);

            // ── Bancos: Cuenta Financiera ────────────────────────────────
            case CuentaFinancieraNoEncontradaException cuentaEx:
                return await Escribir(httpContext, 404, "Cuenta financiera no encontrada", cuentaEx.Message, cancellationToken);

            case CuentaFinancieraExcepcionDominio cuentaDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", cuentaDomEx.Message, cancellationToken);

            // ── Bancos: Movimiento Financiero ────────────────────────────
            case MovimientoFinancieroNoEncontradoException movFinEx:
                return await Escribir(httpContext, 404, "Movimiento financiero no encontrado", movFinEx.Message, cancellationToken);

            case MovimientoFinancieroExcepcionDominio movFinDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", movFinDomEx.Message, cancellationToken);

            case TransferenciaNoEncontradaException transEx:
                return await Escribir(httpContext, 404, "Transferencia no encontrada", transEx.Message, cancellationToken);

            case TransferenciaExcepcionDominio transDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", transDomEx.Message, cancellationToken);

            case ConciliacionNoEncontradaException concEx:
                return await Escribir(httpContext, 404, "Conciliación no encontrada", concEx.Message, cancellationToken);

            case ConciliacionExcepcionDominio concDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", concDomEx.Message, cancellationToken);

            // ── Producción: Lote ─────────────────────────────────────────
            case LoteProduccionNoEncontradoException loteEx:
                return await Escribir(httpContext, 404, "Lote de producción no encontrado", loteEx.Message, cancellationToken);

            case LoteProduccionExcepcionDominio loteDomEx:
                return await Escribir(httpContext, 400, "Regla de negocio violada", loteDomEx.Message, cancellationToken);

            // ── Validaciones de dominio (ArgumentException) ──────────────
            case ArgumentException argEx:
                return await Escribir(httpContext, 400, "Datos inválidos", argEx.Message, cancellationToken);

            // ── Catálogo: KeyNotFoundException ───────────────────────────
            case KeyNotFoundException keyEx:
                return await Escribir(httpContext, 404, "No encontrado", keyEx.Message, cancellationToken);

            // ── EF Core: restricciones PostgreSQL en DML (via Npgsql.PostgresException) ───
            case DbUpdateException dbUpdateEx when dbUpdateEx.InnerException is PostgresException pgEx:
                return await EscribirPostgres(httpContext, pgEx, cancellationToken);

            // ── PostgreSQL directo (funciones de BD llamadas con SELECT) ─────────────
            case PostgresException pgSelectEx:
                return await EscribirPostgres(httpContext, pgSelectEx, cancellationToken);

            case InvalidOperationException invEx when invEx.InnerException is PostgresException pgInvEx:
                return await EscribirPostgres(httpContext, pgInvEx, cancellationToken);

            // ── Excepciones propias no listadas arriba (p. ej. *NoEncontrada*) ───────
            case Exception propia when propia.GetType().Namespace?.StartsWith("NutriNor") == true
                                     && propia.GetType().Name.Contains("NoEncontrad"):
                return await Escribir(httpContext, 404, "No encontrado", propia.Message, cancellationToken);

            case Exception propiaDom when propiaDom.GetType().Namespace?.StartsWith("NutriNor") == true:
                return await Escribir(httpContext, 400, "Regla de negocio violada", propiaDom.Message, cancellationToken);

            // ── Excepciones no controladas: exponer mensaje para diagnóstico ──────────
            default:
                return await Escribir(httpContext, 500, "Error interno",
                    $"[{exception.GetType().Name}] {exception.Message}", cancellationToken);
        }
    }

    private static async ValueTask<bool> EscribirPostgres(HttpContext ctx, PostgresException pgEx, CancellationToken ct)
    {
        var campo = pgEx.ColumnName ?? pgEx.ConstraintName;
        return pgEx.SqlState switch
        {
            "23505" => await Escribir(ctx, 409, "Conflicto de datos",
                           "Ya existe un registro con esos datos" + (pgEx.ConstraintName is null ? "." : $" ({pgEx.ConstraintName})."), ct),
            "23503" => await Escribir(ctx, 400, "Referencia inválida",
                           "El registro referenciado no existe o está en uso" + (pgEx.ConstraintName is null ? "." : $" ({pgEx.ConstraintName})."), ct),
            "23502" => await Escribir(ctx, 400, "Datos incompletos",
                           "Un campo requerido no tiene valor" + (campo is null ? "." : $": {campo}."), ct),
            "23514" => await Escribir(ctx, 400, "Valor inválido",
                           "Un campo contiene un valor no permitido" + (campo is null ? "." : $" ({campo})."), ct),
            "22001" => await Escribir(ctx, 400, "Texto demasiado largo",
                           "Un texto supera el largo permitido" + (campo is null ? "" : $" ({campo})") + ": " + pgEx.MessageText, ct),
            "22003" or "22P02" or "22007" or "22008" => await Escribir(ctx, 400, "Datos inválidos", pgEx.MessageText, ct),
            "P0001" or "P0002" => await Escribir(ctx, 400, "Regla de negocio violada", pgEx.MessageText, ct),
            _      => await Escribir(ctx, 500, "Error de base de datos", $"[{pgEx.SqlState}] {pgEx.MessageText}", ct),
        };
    }

    private static async ValueTask<bool> Escribir(
        HttpContext ctx, int status, string title, string detail, CancellationToken ct)
    {
        ctx.Response.StatusCode = status;
        await ctx.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title  = title,
            Detail = detail
        }, ct);
        return true;
    }
}
