using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.CreditoCompra_.Web.Infraestructura.Persistencia;

public class LetraCreditoConfiguration : IEntityTypeConfiguration<LetraCredito>
{
    public void Configure(EntityTypeBuilder<LetraCredito> builder)
    {
        builder.ToTable("letra_credito");

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id)
               .HasColumnName("id_letra_credito")
               .UseIdentityColumn();

        builder.Property(l => l.IdCreditoCompra)
               .HasColumnName("id_credito_compra")
               .IsRequired();

        builder.Property(l => l.NumeroLetra)
               .HasColumnName("numero_letra")
               .IsRequired();

        builder.Property(l => l.DocumentoReferencia)
               .HasColumnName("documento_referencia")
               .HasMaxLength(80);

        builder.Property(l => l.FechaEmision)
               .HasColumnName("fecha_emision")
               .IsRequired();

        builder.Property(l => l.FechaLimite)
               .HasColumnName("fecha_limite")
               .IsRequired();

        builder.Property(l => l.Importe)
               .HasColumnName("importe")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(l => l.MontoPagado)
               .HasColumnName("monto_pagado")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(l => l.Estado)
               .HasColumnName("estado")
               .HasMaxLength(20)
               .IsRequired();

        // Relación configurada desde CreditoCompraConfiguration (HasMany → Letras)
    }
}
