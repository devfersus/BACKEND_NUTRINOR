using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.Compra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Compra_.Web.Infraestructura.Persistencia;

public class GastoCompraConfiguration : IEntityTypeConfiguration<GastoCompra>
{
    public void Configure(EntityTypeBuilder<GastoCompra> builder)
    {
        builder.ToTable("gasto_compra");

        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id)
               .HasColumnName("id_gasto_compra")
               .ValueGeneratedOnAdd();

        builder.Property(g => g.IdCompra)
               .HasColumnName("id_compra")
               .IsRequired();

        builder.Property(g => g.IdConcepto)
               .HasColumnName("id_concepto")
               .IsRequired();

        builder.Property(g => g.Monto)
               .HasColumnName("monto")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(g => g.Nota)
               .HasColumnName("nota")
               .HasMaxLength(200);

        // Relación configurada desde CompraConfiguration (HasMany → Gastos)
    }
}
