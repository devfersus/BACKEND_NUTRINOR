using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Catalogos_.Web.Infraestructura.Persistencia;

public class TipoDocumentoConfiguration : IEntityTypeConfiguration<TipoDocumento>
{
    public void Configure(EntityTypeBuilder<TipoDocumento> builder)
    {
        builder.ToTable("tipo_documento");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
               .HasColumnName("id_tipo_documento");

        builder.Property(t => t.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(40)
               .IsRequired();

        builder.Property(t => t.CodigoSunat)
               .HasColumnName("codigo_sunat")
               .HasColumnType("char(1)")
               .IsRequired();

        builder.Property(t => t.Longitud)
               .HasColumnName("longitud");

        builder.Property(t => t.Activo)
               .HasColumnName("activo")
               .IsRequired();
    }
}
