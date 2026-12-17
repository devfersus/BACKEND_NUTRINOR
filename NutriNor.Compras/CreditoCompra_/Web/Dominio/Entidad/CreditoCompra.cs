using NutriNor.Compras.CreditoCompra_.Web.Dominio.Excepciones;

namespace NutriNor.Compras.CreditoCompra_.Web.Dominio.Entidad;

/// <summary>
/// Crédito de compra (financiamiento). Mapea la tabla "credito_compra".
/// </summary>
public class CreditoCompra
{
    public int      Id                  { get; private set; }
    public string   AsignarA            { get; private set; } = "PROVEEDOR";
    public int?     IdProveedor         { get; private set; }
    public int?     IdEntidadFinanciera { get; private set; }
    public bool     SinComprobante      { get; private set; }
    public decimal  Monto               { get; private set; }
    public int      IdMoneda            { get; private set; } = 1;
    public decimal  TipoCambio          { get; private set; } = 1m;
    public DateOnly FechaEmision        { get; private set; }
    public string   ModoPago            { get; private set; } = "MENSUAL";
    public string   TipoLetra           { get; private set; } = "LETRA";
    public short    NumeroLetras        { get; private set; } = 1;
    public decimal  MontoPagado         { get; private set; }
    public string   Estado              { get; private set; } = "PENDIENTE";
    public int?     IdUsuario           { get; private set; }
    public DateTime FechaRegistro       { get; private set; }

    // Navegación
    public ICollection<CreditoCompraComprobante> Comprobantes { get; private set; } = [];
    public ICollection<LetraCredito>             Letras       { get; private set; } = [];

    private CreditoCompra() { }

    public static CreditoCompra Registrar(
        string   asignarA,
        int?     idProveedor,
        int?     idEntidadFinanciera,
        bool     sinComprobante,
        decimal  monto,
        int      idMoneda,
        decimal  tipoCambio,
        DateOnly fechaEmision,
        string   modoPago,
        string   tipoLetra,
        short    numeroLetras,
        int?     idUsuario)
    {
        ValidarAsignarA(asignarA);
        ValidarModoPago(modoPago);
        ValidarTipoLetra(tipoLetra);
        if (monto < 0)
            throw new CreditoCompraExcepcionDominio("El monto del crédito no puede ser negativo.");
        if (numeroLetras <= 0)
            throw new CreditoCompraExcepcionDominio("El número de letras debe ser mayor a cero.");
        if (asignarA == "PROVEEDOR" && idProveedor is null)
            throw new CreditoCompraExcepcionDominio("Debe especificar el proveedor cuando el crédito se asigna a un proveedor.");
        if (asignarA == "ENTIDAD" && idEntidadFinanciera is null)
            throw new CreditoCompraExcepcionDominio("Debe especificar la entidad financiera cuando el crédito se asigna a una entidad.");

        return new CreditoCompra
        {
            AsignarA            = asignarA,
            IdProveedor         = idProveedor,
            IdEntidadFinanciera = idEntidadFinanciera,
            SinComprobante      = sinComprobante,
            Monto               = monto,
            IdMoneda            = idMoneda,
            TipoCambio          = tipoCambio,
            FechaEmision        = fechaEmision,
            ModoPago            = modoPago,
            TipoLetra           = tipoLetra,
            NumeroLetras        = numeroLetras,
            MontoPagado         = 0m,
            Estado              = "PENDIENTE",
            IdUsuario           = idUsuario,
            FechaRegistro       = DateTime.Now
        };
    }

    public void Actualizar(
        string   modoPago,
        string   tipoLetra,
        short    numeroLetras,
        decimal  monto,
        DateOnly fechaEmision)
    {
        if (Estado != "PENDIENTE")
            throw new CreditoCompraExcepcionDominio("Solo se puede modificar un crédito en estado PENDIENTE.");
        ValidarModoPago(modoPago);
        ValidarTipoLetra(tipoLetra);
        if (monto < 0)
            throw new CreditoCompraExcepcionDominio("El monto del crédito no puede ser negativo.");
        if (numeroLetras <= 0)
            throw new CreditoCompraExcepcionDominio("El número de letras debe ser mayor a cero.");

        ModoPago     = modoPago;
        TipoLetra    = tipoLetra;
        NumeroLetras = numeroLetras;
        Monto        = monto;
        FechaEmision = fechaEmision;
    }

    public void AplicarPago(decimal montoPagado)
    {
        if (montoPagado < 0)
            throw new CreditoCompraExcepcionDominio("El monto pagado no puede ser negativo.");
        MontoPagado = montoPagado;
        if (MontoPagado >= Monto && Monto > 0)
            Estado = "PAGADO";
    }

    public void Eliminar()
    {
        if (Estado == "PAGADO")
            throw new CreditoCompraExcepcionDominio("No se puede eliminar un crédito ya pagado.");
        Estado = "ELIMINADO";
    }

    private static void ValidarAsignarA(string asignarA)
    {
        if (asignarA != "PROVEEDOR" && asignarA != "ENTIDAD")
            throw new CreditoCompraExcepcionDominio("El campo AsignarA debe ser PROVEEDOR o ENTIDAD.");
    }

    private static void ValidarModoPago(string modoPago)
    {
        string[] validos = ["SEMANAL", "QUINCENAL", "MENSUAL"];
        if (!validos.Contains(modoPago))
            throw new CreditoCompraExcepcionDominio($"ModoPago inválido. Valores permitidos: {string.Join(", ", validos)}.");
    }

    private static void ValidarTipoLetra(string tipoLetra)
    {
        if (tipoLetra != "LETRA" && tipoLetra != "FACTURA")
            throw new CreditoCompraExcepcionDominio("El TipoLetra debe ser LETRA o FACTURA.");
    }
}
