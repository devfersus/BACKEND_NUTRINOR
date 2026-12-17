using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Venta_.Web.Infraestructura.Persistencia;

public class CuotaVentaConfiguration : IEntityTypeConfiguration<CuotaVenta>
{
    public void Configure(EntityTypeBuilder<CuotaVenta> builder)
    {
        builder.ToTable("cuota_venta");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_cuota_venta");

        builder.Property(c => c.IdVenta)
               .HasColumnName("id_venta")
               .IsRequired();

        builder.Property(c => c.Numero)
               .HasColumnName("numero_cuota")
               .IsRequired();

        builder.Property(c => c.Monto)
               .HasColumnName("monto")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.FechaLimite)
               .HasColumnName("fecha_vencimiento")
               .IsRequired();

        builder.Property(c => c.Pagado)
               .HasColumnName("pagado")
               .IsRequired();

        builder.HasIndex(c => new { c.IdVenta, c.Numero })
               .IsUnique()
               .HasDatabaseName("uq_cuota_venta");
    }
}
