using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Venta_.Web.Infraestructura.Persistencia;

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.ToTable("venta");

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id)
               .HasColumnName("id_venta");

        builder.Property(v => v.IdTipoComprobante)
               .HasColumnName("id_tipo_comprobante")
               .IsRequired();

        builder.Property(v => v.IdSerie)
               .HasColumnName("id_serie")
               .IsRequired();

        builder.Property(v => v.Serie)
               .HasColumnName("serie")
               .HasMaxLength(4)
               .IsRequired();

        builder.Property(v => v.Numero)
               .HasColumnName("numero");

        // GENERATED ALWAYS AS → solo lectura
        builder.Property(v => v.NumeroComprobante)
               .HasColumnName("numero_comprobante")
               .HasMaxLength(13)
               .HasComputedColumnSql("serie || '-' || lpad(COALESCE(numero,0)::text, 8, '0')", stored: true)
               .ValueGeneratedOnAddOrUpdate();

        builder.Property(v => v.IdCliente)
               .HasColumnName("id_cliente")
               .IsRequired();

        builder.Property(v => v.IdMoneda)
               .HasColumnName("id_moneda")
               .IsRequired();

        builder.Property(v => v.TipoCambio)
               .HasColumnName("tipo_cambio")
               .HasColumnType("numeric(10,4)")
               .IsRequired();

        builder.Property(v => v.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(v => v.IdEmpleado)
               .HasColumnName("id_empleado");

        builder.Property(v => v.FechaHora)
               .HasColumnName("fecha_hora")
               .IsRequired();

        builder.Property(v => v.FechaEmision)
               .HasColumnName("fecha_emision")
               .IsRequired();

        builder.Property(v => v.FechaVencimiento)
               .HasColumnName("fecha_vencimiento");

        builder.Property(v => v.DiasCredito)
               .HasColumnName("dias_credito");

        builder.Property(v => v.EsCredito)
               .HasColumnName("es_credito")
               .IsRequired();

        builder.Property(v => v.Observacion)
               .HasColumnName("observacion")
               .HasMaxLength(400);

        builder.Property(v => v.NombreCliente)
               .HasColumnName("nombre_cliente")
               .HasMaxLength(200);

        builder.Property(v => v.DocumentoCliente)
               .HasColumnName("documento_cliente")
               .HasMaxLength(20);

        builder.Property(v => v.DireccionCliente)
               .HasColumnName("direccion_cliente")
               .HasMaxLength(300);

        builder.Property(v => v.OrigenVenta)
               .HasColumnName("origen_venta")
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(v => v.IgvIncluido)
               .HasColumnName("igv_incluido")
               .IsRequired();

        builder.Property(v => v.TipoImpresion)
               .HasColumnName("tipo_impresion")
               .HasMaxLength(6)
               .IsRequired();

        builder.Property(v => v.Subtotal)
               .HasColumnName("subtotal")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(v => v.Igv)
               .HasColumnName("igv")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(v => v.Isc)
               .HasColumnName("isc")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(v => v.Icbper)
               .HasColumnName("icbper")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(v => v.DescuentoGlobal)
               .HasColumnName("descuento_global")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(v => v.DescuentoTotal)
               .HasColumnName("descuento_total")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(v => v.Total)
               .HasColumnName("total")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(v => v.MontoPagado)
               .HasColumnName("monto_pagado")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        // GENERATED ALWAYS AS → solo lectura
        builder.Property(v => v.SaldoPendiente)
               .HasColumnName("saldo_pendiente")
               .HasColumnType("numeric(14,2)")
               .HasComputedColumnSql("total - monto_pagado", stored: true)
               .ValueGeneratedOnAddOrUpdate();

        builder.Property(v => v.IdMotivoNotaCredito)
               .HasColumnName("id_motivo_nota_credito");

        builder.Property(v => v.Estado)
               .HasColumnName("estado")
               .HasMaxLength(10)
               .IsRequired();

        builder.Property(v => v.IdCaja)
               .HasColumnName("id_caja");

        builder.Property(v => v.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(v => v.FechaEliminacion)
               .HasColumnName("fecha_eliminacion");

        // Relaciones
        builder.HasMany(v => v.Detalles)
               .WithOne(d => d.VentaNav)
               .HasForeignKey(d => d.IdVenta)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.Cuotas)
               .WithOne(c => c.VentaNav)
               .HasForeignKey(c => c.IdVenta)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.Comprobantes)
               .WithOne(c => c.VentaNav)
               .HasForeignKey(c => c.IdVenta)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(v => v.Despachos)
               .WithOne(o => o.VentaNav)
               .HasForeignKey(o => o.IdVenta)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
