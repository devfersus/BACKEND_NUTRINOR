using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Catalogos_.Web.Infraestructura.Persistencia;

public class AlmacenConfiguration : IEntityTypeConfiguration<Almacen>
{
    public void Configure(EntityTypeBuilder<Almacen> builder)
    {
        builder.ToTable("almacen");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_almacen")
               .UseIdentityColumn();

        builder.Property(x => x.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(80)
               .IsRequired();

        builder.Property(x => x.Ubicacion)
               .HasColumnName("direccion")
               .HasMaxLength(200);

        builder.Property(x => x.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(x => x.Nombre).IsUnique();
    }
}
