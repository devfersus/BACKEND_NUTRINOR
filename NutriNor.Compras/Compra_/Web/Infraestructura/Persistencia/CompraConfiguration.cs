using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.Compra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Compra_.Web.Infraestructura.Persistencia;

public class CompraConfiguration : IEntityTypeConfiguration<Compra>
{
    public void Configure(EntityTypeBuilder<Compra> builder)
    {
        builder.ToTable("compra");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_compra")
               .ValueGeneratedOnAdd();

        builder.Property(c => c.IdProveedor)
               .HasColumnName("id_proveedor")
               .IsRequired();

        builder.Property(c => c.TipoCompra)
               .HasColumnName("tipo_compra")
               .HasMaxLength(7)
               .IsRequired();

        builder.Property(c => c.FechaCompra)
               .HasColumnName("fecha_compra")
               .IsRequired();

        builder.Property(c => c.IdTipoDocumentoCompra)
               .HasColumnName("id_tipo_documento_compra")
               .IsRequired();

        builder.Property(c => c.NumeroDocumento)
               .HasColumnName("numero_documento")
               .HasMaxLength(30);

        builder.Property(c => c.IdMoneda)
               .HasColumnName("id_moneda")
               .IsRequired();

        builder.Property(c => c.TipoCambio)
               .HasColumnName("tipo_cambio")
               .HasColumnType("numeric(10,4)")
               .IsRequired();

        builder.Property(c => c.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(c => c.GuiasRemision)
               .HasColumnName("guias_remision")
               .HasMaxLength(200);

        builder.Property(c => c.FechaVencimiento)
               .HasColumnName("fecha_vencimiento");

        builder.Property(c => c.Observacion)
               .HasColumnName("observacion")
               .HasMaxLength(400);

        builder.Property(c => c.ArchivoAdjunto)
               .HasColumnName("archivo_adjunto")
               .HasMaxLength(255);

        builder.Property(c => c.Subtotal)
               .HasColumnName("subtotal")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.SubtotalManual)
               .HasColumnName("subtotal_manual")
               .HasColumnType("numeric(14,2)");

        builder.Property(c => c.Igv)
               .HasColumnName("igv")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.TotalGastos)
               .HasColumnName("total_gastos")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.Total)
               .HasColumnName("total")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.MontoPagado)
               .HasColumnName("monto_pagado")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        // Columna GENERATED ALWAYS AS → EF nunca la escribe
        builder.Property(c => c.SaldoPendiente)
               .HasColumnName("saldo_pendiente")
               .HasColumnType("numeric(14,2)")
               .HasComputedColumnSql("total - monto_pagado", stored: true);

        builder.Property(c => c.Estado)
               .HasColumnName("estado")
               .HasMaxLength(9)
               .IsRequired();

        builder.Property(c => c.StockAplicado)
               .HasColumnName("stock_aplicado")
               .IsRequired();

        builder.Property(c => c.Verificado)
               .HasColumnName("verificado")
               .IsRequired();

        builder.Property(c => c.FechaVerificacion)
               .HasColumnName("fecha_verificacion");

        builder.Property(c => c.IdOrdenCompra)
               .HasColumnName("id_orden_compra");

        builder.Property(c => c.IdCompraOrigen)
               .HasColumnName("id_compra_origen");

        builder.Property(c => c.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(c => c.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.Property(c => c.FechaEliminacion)
               .HasColumnName("fecha_eliminacion");

        builder.HasMany(c => c.Detalles)
               .WithOne(d => d.CompraNav)
               .HasForeignKey(d => d.IdCompra)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Gastos)
               .WithOne(g => g.CompraNav)
               .HasForeignKey(g => g.IdCompra)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Pagos)
               .WithOne(p => p.CompraNav)
               .HasForeignKey(p => p.IdCompra)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
