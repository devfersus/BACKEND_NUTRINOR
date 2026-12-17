using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Catalogos_.Web.Infraestructura.Persistencia;

public class TipoProductoConfiguration : IEntityTypeConfiguration<TipoProducto>
{
    public void Configure(EntityTypeBuilder<TipoProducto> builder)
    {
        builder.ToTable("tipo_producto");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_tipo_producto")
               .IsRequired();

        builder.Property(x => x.Nombre)
               .HasColumnName("descripcion")
               .HasMaxLength(30)
               .IsRequired();
    }
}
