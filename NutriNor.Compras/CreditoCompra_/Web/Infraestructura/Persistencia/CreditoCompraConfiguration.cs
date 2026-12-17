using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.CreditoCompra_.Web.Infraestructura.Persistencia;

public class CreditoCompraConfiguration : IEntityTypeConfiguration<CreditoCompra>
{
    public void Configure(EntityTypeBuilder<CreditoCompra> builder)
    {
        builder.ToTable("credito_compra");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_credito_compra")
               .UseIdentityColumn();

        builder.Property(c => c.AsignarA)
               .HasColumnName("asignar_a")
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(c => c.IdProveedor)
               .HasColumnName("id_proveedor");

        builder.Property(c => c.IdEntidadFinanciera)
               .HasColumnName("id_entidad_financiera");

        builder.Property(c => c.SinComprobante)
               .HasColumnName("sin_comprobante")
               .IsRequired();

        builder.Property(c => c.Monto)
               .HasColumnName("monto")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.IdMoneda)
               .HasColumnName("id_moneda")
               .IsRequired();

        builder.Property(c => c.TipoCambio)
               .HasColumnName("tipo_cambio")
               .HasColumnType("numeric(10,4)")
               .IsRequired();

        builder.Property(c => c.FechaEmision)
               .HasColumnName("fecha_emision")
               .IsRequired();

        builder.Property(c => c.ModoPago)
               .HasColumnName("modo_pago")
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(c => c.TipoLetra)
               .HasColumnName("tipo_letra")
               .HasMaxLength(10)
               .IsRequired();

        builder.Property(c => c.NumeroLetras)
               .HasColumnName("numero_letras")
               .IsRequired();

        builder.Property(c => c.MontoPagado)
               .HasColumnName("monto_pagado")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.Estado)
               .HasColumnName("estado")
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(c => c.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(c => c.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.HasMany(c => c.Comprobantes)
               .WithOne(x => x.CreditoCompraNav)
               .HasForeignKey(x => x.IdCreditoCompra)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Letras)
               .WithOne(l => l.CreditoCompraNav)
               .HasForeignKey(l => l.IdCreditoCompra)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
