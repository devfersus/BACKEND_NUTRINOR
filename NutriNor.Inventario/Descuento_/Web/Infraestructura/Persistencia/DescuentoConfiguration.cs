using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Descuento_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Descuento_.Web.Infraestructura.Persistencia;

public class DescuentoConfiguration : IEntityTypeConfiguration<Descuento>
{
    public void Configure(EntityTypeBuilder<Descuento> builder)
    {
        builder.ToTable("descuento");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
               .HasColumnName("id_descuento")
               .UseIdentityColumn();

        builder.Property(d => d.TipoValor)
               .HasColumnName("tipo_valor")
               .HasColumnType("char(1)")
               .IsRequired();

        builder.Property(d => d.Valor)
               .HasColumnName("valor")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(d => d.FechaDesde)
               .HasColumnName("fecha_desde")
               .IsRequired();

        builder.Property(d => d.FechaHasta)
               .HasColumnName("fecha_hasta")
               .IsRequired();

        builder.Property(d => d.LimiteUso)
               .HasColumnName("limite_uso");

        builder.Property(d => d.VecesUsado)
               .HasColumnName("veces_usado")
               .HasDefaultValue(0)
               .IsRequired();

        builder.Property(d => d.AplicarA)
               .HasColumnName("aplicar_a")
               .HasColumnType("char(1)")
               .IsRequired();

        builder.Property(d => d.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.Property(d => d.FechaCreacion)
               .HasColumnName("fecha_creacion")
               .IsRequired();

        builder.HasMany(d => d.Productos)
               .WithOne(p => p.DescuentoNav)
               .HasForeignKey(p => p.IdDescuento)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Categorias)
               .WithOne(c => c.DescuentoNav)
               .HasForeignKey(c => c.IdDescuento)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
