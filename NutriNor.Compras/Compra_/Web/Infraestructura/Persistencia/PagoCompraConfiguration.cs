using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.Compra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Compra_.Web.Infraestructura.Persistencia;

public class PagoCompraConfiguration : IEntityTypeConfiguration<PagoCompra>
{
    public void Configure(EntityTypeBuilder<PagoCompra> builder)
    {
        builder.ToTable("pago_compra");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
               .HasColumnName("id_pago_compra")
               .ValueGeneratedOnAdd();

        builder.Property(p => p.IdMovimientoFinanciero)
               .HasColumnName("id_movimiento_financiero")
               .IsRequired();

        builder.Property(p => p.IdCompra)
               .HasColumnName("id_compra")
               .IsRequired();

        builder.Property(p => p.Monto)
               .HasColumnName("monto")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.HasIndex(p => new { p.IdMovimientoFinanciero, p.IdCompra })
               .IsUnique()
               .HasDatabaseName("uq_pago_compra");

        // Relación configurada desde CompraConfiguration (HasMany → Pagos)
    }
}
