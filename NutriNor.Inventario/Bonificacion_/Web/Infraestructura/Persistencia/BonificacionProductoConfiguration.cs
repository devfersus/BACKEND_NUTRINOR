using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Bonificacion_.Web.Infraestructura.Persistencia;

public class BonificacionProductoConfiguration : IEntityTypeConfiguration<BonificacionProducto>
{
    public void Configure(EntityTypeBuilder<BonificacionProducto> builder)
    {
        builder.ToTable("bonificacion_producto");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_bonificacion_producto")
               .UseIdentityColumn();

        builder.Property(x => x.IdBonificacion)
               .HasColumnName("id_bonificacion")
               .IsRequired();

        builder.Property(x => x.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.HasIndex(x => new { x.IdBonificacion, x.IdProducto }).IsUnique();
    }
}
