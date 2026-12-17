using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Contactos.Proveedor_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Proveedor_.Web.Infraestructura.Persistencia;

public class ProveedorConfiguration : IEntityTypeConfiguration<Proveedor>
{
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.ToTable("proveedor");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
               .HasColumnName("id_proveedor");

        builder.Property(p => p.RazonSocial)
               .HasColumnName("razon_social")
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(p => p.IdTipoDocumento)
               .HasColumnName("id_tipo_documento")
               .IsRequired();

        builder.Property(p => p.NumeroDocumento)
               .HasColumnName("numero_documento")
               .HasMaxLength(15);

        builder.Property(p => p.Direccion)
               .HasColumnName("direccion")
               .HasMaxLength(255);

        builder.Property(p => p.Telefono)
               .HasColumnName("telefono")
               .HasMaxLength(20);

        builder.Property(p => p.Correo)
               .HasColumnName("correo")
               .HasMaxLength(120);

        builder.Property(p => p.IdCategoriaProveedor)
               .HasColumnName("id_categoria_proveedor");

        builder.Property(p => p.IdEmpleado)
               .HasColumnName("id_empleado");

        builder.Property(p => p.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.Property(p => p.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.Property(p => p.FechaEliminacion)
               .HasColumnName("fecha_eliminacion");

        // Relaciones
        builder.HasOne(p => p.TipoDocumentoNav)
               .WithMany()
               .HasForeignKey(p => p.IdTipoDocumento);

        builder.HasOne(p => p.CategoriaProveedorNav)
               .WithMany()
               .HasForeignKey(p => p.IdCategoriaProveedor);
    }
}
