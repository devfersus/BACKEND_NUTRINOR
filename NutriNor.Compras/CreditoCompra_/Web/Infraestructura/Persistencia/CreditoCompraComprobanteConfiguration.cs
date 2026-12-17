using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.CreditoCompra_.Web.Infraestructura.Persistencia;

public class CreditoCompraComprobanteConfiguration : IEntityTypeConfiguration<CreditoCompraComprobante>
{
    public void Configure(EntityTypeBuilder<CreditoCompraComprobante> builder)
    {
        builder.ToTable("credito_compra_comprobante");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_credito_compra_comprobante")
               .UseIdentityColumn();

        builder.Property(x => x.IdCreditoCompra)
               .HasColumnName("id_credito_compra")
               .IsRequired();

        builder.Property(x => x.IdCompra)
               .HasColumnName("id_compra")
               .IsRequired();

        // Relación configurada desde CreditoCompraConfiguration (HasMany → Comprobantes)
    }
}
