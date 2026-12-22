using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Api.Login_.Web.Dominio.Entidad;

namespace NutriNor.Api.Login_.Web.Infraestructura.Persistencia;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuario");

        builder.HasKey(u => u.IdUsuario);
        builder.Property(u => u.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(u => u.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(120)
               .IsRequired();

        builder.Property(u => u.NombreUsuario)
               .HasColumnName("nombre_usuario")
               .HasMaxLength(40)
               .IsRequired();

        builder.HasIndex(u => u.NombreUsuario)
               .IsUnique();

        builder.Property(u => u.IdEmpleado)
               .HasColumnName("id_empleado");

        builder.Property(u => u.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.Property(u => u.Perfil)
               .HasColumnName("perfil")
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(u => u.ClaveHash)
               .HasColumnName("clave_hash")
               .HasMaxLength(100);

        // Sin valor por omisión en el modelo: se envía siempre, también cuando es false
        builder.Property(u => u.ClaveTemporal)
               .HasColumnName("clave_temporal")
               .IsRequired();
    }
}
