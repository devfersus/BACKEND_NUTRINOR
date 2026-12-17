using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Catalogos_.Web.Infraestructura.Persistencia;

public class CategoriaClienteConfiguration : IEntityTypeConfiguration<CategoriaCliente>
{
    public void Configure(EntityTypeBuilder<CategoriaCliente> builder)
    {
        builder.ToTable("categoria_cliente");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_categoria_cliente");

        builder.Property(c => c.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(c => c.IdPadre)
               .HasColumnName("id_categoria_cliente_padre");

        builder.Property(c => c.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasOne(c => c.Padre)
               .WithMany(c => c.Hijos)
               .HasForeignKey(c => c.IdPadre)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
