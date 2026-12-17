using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Contactos.Empleado_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Empleado_.Web.Infraestructura.Persistencia;

public class EmpleadoConfiguration : IEntityTypeConfiguration<Empleado>
{
    public void Configure(EntityTypeBuilder<Empleado> builder)
    {
        builder.ToTable("empleado");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
               .HasColumnName("id_empleado");

        builder.Property(e => e.Nombres)
               .HasColumnName("nombres")
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(e => e.Apellidos)
               .HasColumnName("apellidos")
               .HasMaxLength(100);

        // Columna GENERATED ALWAYS AS: solo lectura en EF
        builder.Property(e => e.NombreCompleto)
               .HasColumnName("nombre_completo")
               .HasMaxLength(201)
               .ValueGeneratedOnAddOrUpdate();

        builder.Property(e => e.NumeroDocumento)
               .HasColumnName("numero_documento")
               .HasMaxLength(15);

        builder.HasIndex(e => e.NumeroDocumento)
               .IsUnique();

        builder.Property(e => e.Direccion)
               .HasColumnName("direccion")
               .HasMaxLength(255);

        builder.Property(e => e.Correo)
               .HasColumnName("correo")
               .HasMaxLength(120);

        builder.Property(e => e.Telefono)
               .HasColumnName("telefono")
               .HasMaxLength(20);

        builder.Property(e => e.IdRol)
               .HasColumnName("id_rol")
               .IsRequired();

        builder.Property(e => e.FechaNacimiento)
               .HasColumnName("fecha_nacimiento");

        builder.Property(e => e.Sexo)
               .HasColumnName("sexo")
               .HasColumnType("char(1)");

        builder.Property(e => e.Imagen)
               .HasColumnName("imagen")
               .HasMaxLength(255);

        builder.Property(e => e.Slug)
               .HasColumnName("slug")
               .HasMaxLength(60);

        builder.HasIndex(e => e.Slug)
               .IsUnique();

        builder.Property(e => e.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.Property(e => e.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.Property(e => e.FechaEliminacion)
               .HasColumnName("fecha_eliminacion");

        // Navegación: RolNav usa IdRol como FK (evita que EF genere "rol_nav_id")
        builder.HasOne(e => e.RolNav)
               .WithMany()
               .HasForeignKey(e => e.IdRol);
    }
}
