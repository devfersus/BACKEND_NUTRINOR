using System.Text;
using Microsoft.Extensions.Configuration;

namespace NutriNor.Api.Servicios;

/// <summary>
/// Genera bytes ESC/POS compatibles con EPSON TM-T20III (80mm, 42 chars/línea Font A).
/// El cliente (frontend/desktop) envía los bytes al puerto USB de la impresora.
/// </summary>
public class EscPosService(IConfiguration config)
{
    // ── Comandos ESC/POS ─────────────────────────────────────────────────
    private static readonly byte[] Inicializar         = [0x1B, 0x40];
    private static readonly byte[] AlignCentro         = [0x1B, 0x61, 0x01];
    private static readonly byte[] AlignIzquierda      = [0x1B, 0x61, 0x00];
    private static readonly byte[] AlignDerecha        = [0x1B, 0x61, 0x02];
    private static readonly byte[] TextoNegrita        = [0x1B, 0x45, 0x01];
    private static readonly byte[] TextoNormal         = [0x1B, 0x45, 0x00];
    private static readonly byte[] TamanioDoble        = [0x1D, 0x21, 0x11]; // doble ancho + alto
    private static readonly byte[] TamanioNormal       = [0x1D, 0x21, 0x00];
    private static readonly byte[] CortePapel          = [0x1D, 0x56, 0x41, 0x03];
    private static readonly byte[] SaltarLinea         = [0x0A];
    // Código de página 858 (Latin / soporta caracteres con tilde)
    private static readonly byte[] CodigoPagina858     = [0x1B, 0x74, 0x13];

    private const int AnchoPapel = 42; // caracteres en Font A

    // ── Ticket de Venta ──────────────────────────────────────────────────

    /// <summary>
    /// Genera los bytes ESC/POS para el ticket de una venta.
    /// </summary>
    public byte[] GenerarTicketVenta(TicketVentaData data)
    {
        var emp = config.GetSection("Empresa");
        var nombreEmpresa = emp["Nombre"] ?? "NUTRINOR SAC";
        var ruc           = emp["Ruc"]    ?? "";
        var direccion     = emp["Direccion"] ?? "";
        var piePagina     = emp["PiePagina"] ?? "Gracias por su compra";

        using var ms = new MemoryStream();

        void Escribe(byte[] bytes) => ms.Write(bytes);
        void Texto(string s)       => ms.Write(Encoding.GetEncoding(858).GetBytes(s));   // igual a la página 858 que se le indica a la impresora
        void Linea(string s = "")  { Texto(s); Escribe(SaltarLinea); }
        void Separador()           => Linea(new string('=', AnchoPapel));

        // ── Encabezado ────────────────────────────────────────────────
        Escribe(Inicializar);
        Escribe(CodigoPagina858);

        Escribe(AlignCentro);
        Escribe(TextoNegrita);
        Escribe(TamanioDoble);
        Linea(nombreEmpresa);
        Escribe(TamanioNormal);
        Escribe(TextoNormal);
        if (!string.IsNullOrEmpty(ruc))
            Linea($"RUC: {ruc}");
        if (!string.IsNullOrEmpty(direccion))
            Linea(direccion);
        Escribe(SaltarLinea);

        // ── Tipo comprobante y número ─────────────────────────────────
        Separador();
        Escribe(TextoNegrita);
        Linea(data.TipoComprobante.ToUpperInvariant());
        Linea(data.NumeroComprobante);
        Escribe(TextoNormal);

        // ── Datos de la operación ─────────────────────────────────────
        Escribe(AlignIzquierda);
        Linea($"Fecha : {data.FechaHora:dd/MM/yyyy  HH:mm}");
        Linea($"Cliente: {Truncar(data.NombreCliente, 30)}");
        if (!string.IsNullOrEmpty(data.DocumentoCliente))
            Linea($"Doc.   : {data.DocumentoCliente}");
        Separador();

        // ── Encabezado de items ───────────────────────────────────────
        Texto(PadRight("Cant  Descripcion", AnchoPapel - 15));
        Linea(PadLeft("P.U.    Total", 15));
        Separador();

        // ── Items ─────────────────────────────────────────────────────
        foreach (var item in data.Items)
        {
            var cant = $"{item.Cantidad:N3}".TrimEnd('0').TrimEnd('.');
            var pu   = $"{item.PrecioUnitario:N2}";
            var tot  = $"{item.Total:N2}";

            // Primera línea: cantidad + descripción corta + precios
            var maxDescPrimeraLinea = AnchoPapel - cant.Length - 1 - pu.Length - 1 - tot.Length - 2;
            if (maxDescPrimeraLinea < 5) maxDescPrimeraLinea = 5;

            var desc1 = Truncar(item.Descripcion, maxDescPrimeraLinea);
            Texto(cant.PadRight(5));
            Texto(desc1.PadRight(maxDescPrimeraLinea));
            Texto(pu.PadLeft(pu.Length));
            Texto("  ");
            Linea(tot.PadLeft(tot.Length));

            // Si la descripción es más larga, segunda línea
            if (item.Descripcion.Length > maxDescPrimeraLinea)
            {
                var desc2 = "     " + item.Descripcion[maxDescPrimeraLinea..].Trim();
                Linea(Truncar(desc2, AnchoPapel));
            }

            // Unidad de medida en línea de complemento
            if (!string.IsNullOrEmpty(item.UnidadMedida))
                Linea($"     [{item.UnidadMedida}]");
        }

        // ── Totales ───────────────────────────────────────────────────
        Separador();
        LineTotales("Subtotal S/.", data.Subtotal);
        LineTotales("IGV (18%) S/.", data.Igv);
        if (data.DescuentoTotal > 0)
            LineTotales("Descuento S/.", -data.DescuentoTotal);

        Escribe(TextoNegrita);
        LineTotales("TOTAL S/.", data.Total);
        Escribe(TextoNormal);
        Separador();

        // ── Pie de página ─────────────────────────────────────────────
        Escribe(AlignCentro);
        Escribe(SaltarLinea);
        Linea(piePagina);
        Escribe(SaltarLinea);
        Escribe(SaltarLinea);

        // ── Corte de papel ────────────────────────────────────────────
        Escribe(CortePapel);

        return ms.ToArray();

        // ── Helper local para totales ─────────────────────────────────
        void LineTotales(string etiqueta, decimal valor)
        {
            var valorStr = $"{valor:N2}";
            Texto(etiqueta.PadRight(AnchoPapel - valorStr.Length));
            Linea(valorStr);
        }
    }

    /// <summary>
    /// Genera el ticket como texto plano (para previsualización en frontend).
    /// </summary>
    public string GenerarPreviewTexto(TicketVentaData data)
    {
        var bytes = GenerarTicketVenta(data);
        // Remover bytes de control ESC/POS para solo dejar texto legible
        var sb  = new StringBuilder();
        var enc = Encoding.GetEncoding(858);
        for (int i = 0; i < bytes.Length; i++)
        {
            var b = bytes[i];
            if (b == 0x0A) { sb.AppendLine(); continue; }
            // Saltar comandos ESC/POS completos (comando + parámetros)
            if (b == 0x1B && i + 1 < bytes.Length)
            {
                i += bytes[i + 1] switch { 0x40 => 1, 0x61 or 0x45 or 0x74 or 0x64 => 2, _ => 1 };
                continue;
            }
            if (b == 0x1D && i + 1 < bytes.Length)
            {
                i += bytes[i + 1] switch { 0x56 => 3, 0x21 => 2, _ => 1 };
                continue;
            }
            if (b >= 0x20) sb.Append(enc.GetString(bytes, i, 1));   // incluye tildes y ñ
        }
        return sb.ToString();
    }

    // ── Utilitarios ───────────────────────────────────────────────────────
    private static string Truncar(string s, int max) =>
        s.Length <= max ? s : s[..max];

    private static string PadRight(string s, int width) =>
        s.Length >= width ? s[..width] : s.PadRight(width);

    private static string PadLeft(string s, int width) =>
        s.Length >= width ? s[..width] : s.PadLeft(width);
}

// ── DTOs internos para el ticket ─────────────────────────────────────────────

public record TicketVentaData(
    string               NumeroComprobante,
    string               TipoComprobante,
    DateTime             FechaHora,
    string               NombreCliente,
    string?              DocumentoCliente,
    decimal              Subtotal,
    decimal              Igv,
    decimal              DescuentoTotal,
    decimal              Total,
    List<TicketItemData> Items);

public record TicketItemData(
    string  Descripcion,
    decimal Cantidad,
    string  UnidadMedida,
    decimal PrecioUnitario,
    decimal Total);
