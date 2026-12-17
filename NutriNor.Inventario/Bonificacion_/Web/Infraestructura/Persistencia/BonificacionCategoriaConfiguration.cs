using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Bonificacion_.Web.Infraestructura.Persistencia;

public class BonificacionCategoriaConfiguration : IEntityTypeConfiguration<BonificacionCategoria>
{
    public void Configure(EntityTypeBuilder<BonificacionCategoria> builder)
    {
        builder.ToTable("bonificacion_categoria");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_bonificacion_categoria")
               .UseIdentityColumn();

        builder.Property(x => x.IdBonificacion)
               .HasColumnName("id_bonificacion")
               .IsRequired();

        builder.Property(x => x.IdCategoria)
               .HasColumnName("id_categoria")
               .IsRequired();

        builder.HasIndex(x => new { x.IdBonificacion, x.IdCategoria }).IsUnique();
    }
}
