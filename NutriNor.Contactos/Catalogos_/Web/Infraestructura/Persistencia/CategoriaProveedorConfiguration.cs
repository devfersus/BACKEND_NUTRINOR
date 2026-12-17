using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Catalogos_.Web.Infraestructura.Persistencia;

public class CategoriaProveedorConfiguration : IEntityTypeConfiguration<CategoriaProveedor>
{
    public void Configure(EntityTypeBuilder<CategoriaProveedor> builder)
    {
        builder.ToTable("categoria_proveedor");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_categoria_proveedor");

        builder.Property(c => c.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(c => c.Activo)
               .HasColumnName("activo")
               .IsRequired();
    }
}
