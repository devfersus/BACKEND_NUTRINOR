using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Contactos.Cliente_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Cliente_.Web.Infraestructura.Persistencia;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("cliente");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_cliente");

        builder.Property(c => c.NombreCompleto)
               .HasColumnName("nombre_completo")
               .HasMaxLength(201)
               .IsRequired();

        builder.Property(c => c.IdTipoDocumento)
               .HasColumnName("id_tipo_documento")
               .IsRequired();

        builder.Property(c => c.NumeroDocumento)
               .HasColumnName("numero_documento")
               .HasMaxLength(15);

        builder.Property(c => c.TipoCliente)
               .HasColumnName("tipo_cliente")
               .HasColumnType("char(1)")
               .IsRequired();

        builder.Property(c => c.Correo)
               .HasColumnName("correo")
               .HasMaxLength(120);

        builder.Property(c => c.Telefono)
               .HasColumnName("telefono")
               .HasMaxLength(20);

        builder.Property(c => c.Direccion)
               .HasColumnName("direccion")
               .HasMaxLength(255);

        builder.Property(c => c.Referencia)
               .HasColumnName("referencia")
               .HasMaxLength(255);

        builder.Property(c => c.Ubigeo)
               .HasColumnName("ubigeo")
               .HasMaxLength(6);

        builder.Property(c => c.EstadoCivil)
               .HasColumnName("estado_civil");

        builder.Property(c => c.Sexo)
               .HasColumnName("sexo")
               .HasColumnType("char(1)");

        builder.Property(c => c.FechaNacimiento)
               .HasColumnName("fecha_nacimiento");

        builder.Property(c => c.Encargado)
               .HasColumnName("encargado")
               .HasMaxLength(150);

        builder.Property(c => c.IdCategoriaCliente)
               .HasColumnName("id_categoria_cliente");

        builder.Property(c => c.IdSubcategoriaCliente)
               .HasColumnName("id_subcategoria_cliente");

        builder.Property(c => c.LineaCredito)
               .HasColumnName("linea_credito")
               .HasColumnType("numeric(14,2)");

        builder.Property(c => c.Imagen)
               .HasColumnName("imagen")
               .HasMaxLength(255);

        builder.Property(c => c.Slug)
               .HasColumnName("slug")
               .HasMaxLength(255);

        builder.Property(c => c.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.Property(c => c.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.Property(c => c.FechaEliminacion)
               .HasColumnName("fecha_eliminacion");

        // Relaciones
        builder.HasOne(c => c.TipoDocumentoNav)
               .WithMany()
               .HasForeignKey(c => c.IdTipoDocumento);

        builder.HasOne(c => c.CategoriaClienteNav)
               .WithMany()
               .HasForeignKey(c => c.IdCategoriaCliente);

        builder.HasMany(c => c.Correos)
               .WithOne(x => x.ClienteNav)
               .HasForeignKey(x => x.IdCliente)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Direcciones)
               .WithOne(x => x.ClienteNav)
               .HasForeignKey(x => x.IdCliente)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
