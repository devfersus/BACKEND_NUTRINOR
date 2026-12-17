using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Bonificacion_.Web.Infraestructura.Persistencia;

public class BonificacionConfiguration : IEntityTypeConfiguration<Bonificacion>
{
    public void Configure(EntityTypeBuilder<Bonificacion> builder)
    {
        builder.ToTable("bonificacion");

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
               .HasColumnName("id_bonificacion")
               .UseIdentityColumn();

        builder.Property(b => b.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(120)
               .IsRequired();

        builder.Property(b => b.TipoBonificacion)
               .HasColumnName("tipo_bonificacion")
               .HasColumnType("char(1)")
               .IsRequired();

        builder.Property(b => b.IdProductoBonificacion)
               .HasColumnName("id_producto_bonificacion");

        builder.Property(b => b.CantidadBonificacion)
               .HasColumnName("cantidad_bonificacion")
               .HasColumnType("numeric(12,4)");

        builder.Property(b => b.ValorBonificacion)
               .HasColumnName("valor_bonificacion")
               .HasColumnType("numeric(12,4)");

        builder.Property(b => b.EsPorcentaje)
               .HasColumnName("es_porcentaje")
               .IsRequired();

        builder.Property(b => b.CantidadMinima)
               .HasColumnName("cantidad_minima")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(b => b.IdUnidadMedida)
               .HasColumnName("id_unidad_medida")
               .IsRequired();

        builder.Property(b => b.FechaDesde)
               .HasColumnName("fecha_desde")
               .IsRequired();

        builder.Property(b => b.FechaHasta)
               .HasColumnName("fecha_hasta")
               .IsRequired();

        builder.Property(b => b.LimiteUso)
               .HasColumnName("limite_uso");

        builder.Property(b => b.VecesUsado)
               .HasColumnName("veces_usado")
               .HasDefaultValue(0)
               .IsRequired();

        builder.Property(b => b.AplicarA)
               .HasColumnName("aplicar_a")
               .HasColumnType("char(1)")
               .IsRequired();

        builder.Property(b => b.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.Property(b => b.FechaCreacion)
               .HasColumnName("fecha_creacion")
               .IsRequired();

        builder.HasMany(b => b.Productos)
               .WithOne(p => p.BonificacionNav)
               .HasForeignKey(p => p.IdBonificacion)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(b => b.Categorias)
               .WithOne(c => c.BonificacionNav)
               .HasForeignKey(c => c.IdBonificacion)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
