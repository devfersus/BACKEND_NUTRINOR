using NutriNor.Compartido.Comun;
using NutriNor.Compras.CreditoCompra_.Web.Aplicacion.DTOs;
using NutriNor.Compras.CreditoCompra_.Web.Aplicacion.Ports;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Entidad;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Excepciones;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Interface;

namespace NutriNor.Compras.CreditoCompra_.Web.Aplicacion.CasosUso;

public class CreditoCompraServicioAplicacion(ICreditoCompraRepositorio repositorio, IFuncionesBd funcionesBd) : ICreditoCompraCasoUso
{
    public async Task<CreditoCompraDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var credito = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(credito);
    }

    public async Task<RespuestaPaginada<CreditoCompraListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<CreditoCompraListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<CreditoCompraListadoDTO>> ListarPorProveedorAsync(int idProveedor, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPorProveedorAsync(idProveedor, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<List<CreditoCompraListadoDTO>> ListarPendientesAsync(CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPendientesAsync(ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<List<CreditoCompraListadoDTO>> ListarPagadosAsync(CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPagadosAsync(ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarCreditoCompraDTO request, CancellationToken ct = default)
    {
        if (request.Monto <= 0)
            throw new CreditoCompraExcepcionDominio("El monto del crédito debe ser mayor a cero.");
        if (request.Letras.Count > 0 && Math.Abs(request.Letras.Sum(l => l.Importe) - request.Monto) > 0.05m)
            throw new CreditoCompraExcepcionDominio(
                $"La suma de las letras ({request.Letras.Sum(l => l.Importe):0.00}) no coincide con el monto del crédito ({request.Monto:0.00}).");
        var credito = CreditoCompra.Registrar(
            request.AsignarA, request.IdProveedor, request.IdEntidadFinanciera,
            request.SinComprobante, request.Monto, request.IdMoneda, request.TipoCambio,
            request.FechaEmision, request.ModoPago, request.TipoLetra,
            request.NumeroLetras, request.IdUsuario);

        foreach (var idCompra in request.IdComprobantes)
            credito.Comprobantes.Add(CreditoCompraComprobante.Crear(0, idCompra));

        foreach (var l in request.Letras)
            credito.Letras.Add(LetraCredito.Crear(0, l.NumeroLetra, l.DocumentoReferencia,
                l.FechaEmision, l.FechaLimite, l.Importe));

        await repositorio.AgregarAsync(credito, ct);
        return credito.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarCreditoCompraDTO request, CancellationToken ct = default)
    {
        var credito = await repositorio.ObtenerPorIdAsync(id, ct);
        credito.Actualizar(request.ModoPago, request.TipoLetra, request.NumeroLetras,
                           request.Monto, request.FechaEmision);
        await repositorio.ActualizarAsync(credito, ct);
    }

    public async Task PagarLetraAsync(PagarLetraCreditoDTO request, int? idUsuario, CancellationToken ct = default)
    {
        var letra = await repositorio.ObtenerLetraPorIdAsync(request.IdLetra, ct)
            ?? throw new CreditoCompraNoEncontradaException(request.IdLetra);
        var restante = letra.Importe - letra.MontoPagado;
        if (request.MontoPagado <= 0)
            throw new CreditoCompraExcepcionDominio("El monto a pagar debe ser mayor a cero.");
        if (request.MontoPagado > restante + 0.009m)
            throw new CreditoCompraExcepcionDominio(
                $"El pago ({request.MontoPagado:0.00}) supera lo que falta de la letra {letra.NumeroLetra} ({restante:0.00}).");

        // fn_letra_pagar registra el egreso en Bancos/Caja, lo reparte entre las compras del crédito
        // y actualiza el estado de la letra y del crédito
        var idMetodo = request.IdMetodoPago is > 0 ? request.IdMetodoPago.Value : 1;
        await funcionesBd.EjecutarAsync(
            $"SELECT fn_letra_pagar({request.IdLetra}, {request.MontoPagado}, {idMetodo}, {request.IdCuenta}, {idUsuario})", ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var credito = await repositorio.ObtenerPorIdAsync(id, ct);
        if (credito.MontoPagado > 0)
            throw new CreditoCompraExcepcionDominio("El crédito ya tiene pagos registrados: no se puede eliminar.");
        credito.Eliminar();
        await repositorio.ActualizarAsync(credito, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static CreditoCompraListadoDTO ToListadoDTO(CreditoCompra c) =>
        new(c.Id, c.AsignarA, c.IdProveedor, c.IdEntidadFinanciera,
            c.Monto, c.MontoPagado, c.FechaEmision, c.ModoPago, c.TipoLetra,
            c.NumeroLetras, c.Estado, c.FechaRegistro);

    private static CreditoCompraDetalleDTO ToDetalleDTO(CreditoCompra c) =>
        new(c.Id, c.AsignarA, c.IdProveedor, c.IdEntidadFinanciera,
            c.SinComprobante, c.Monto, c.IdMoneda, c.TipoCambio, c.FechaEmision,
            c.ModoPago, c.TipoLetra, c.NumeroLetras, c.MontoPagado, c.Estado,
            c.IdUsuario, c.FechaRegistro,
            c.Comprobantes.Select(x => new CreditoCompraComprobanteDTO(x.Id, x.IdCompra)).ToList(),
            c.Letras.Select(l => new LetraCreditoDTO(
                l.Id, l.NumeroLetra, l.DocumentoReferencia,
                l.FechaEmision, l.FechaLimite, l.Importe, l.MontoPagado, l.Estado)).ToList());
}
