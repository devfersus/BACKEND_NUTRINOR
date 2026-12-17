using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Venta_.Web.Infraestructura.Persistencia;

public class PagoNotaCreditoConfiguration : IEntityTypeConfiguration<PagoNotaCredito>
{
    public void Configure(EntityTypeBuilder<PagoNotaCredito> builder)
    {
        builder.ToTable("pago_nota_credito");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
               .HasColumnName("id_pago_nota_credito");

        builder.Property(p => p.IdVenta)
               .HasColumnName("id_venta")
               .IsRequired();

        builder.Property(p => p.IdNotaCredito)
               .HasColumnName("id_nota_credito")
               .IsRequired();

        builder.Property(p => p.Monto)
               .HasColumnName("monto")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(p => p.Fecha)
               .HasColumnName("fecha")
               .IsRequired();

        builder.HasIndex(p => new { p.IdVenta, p.IdNotaCredito })
               .IsUnique()
               .HasDatabaseName("uq_pago_nc");

        builder.HasOne<Venta>()
               .WithMany()
               .HasForeignKey(p => p.IdVenta)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Venta>()
               .WithMany()
               .HasForeignKey(p => p.IdNotaCredito)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
