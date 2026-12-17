using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Catalogos_.Web.Infraestructura.Persistencia;

public class TipoDocumentoCompraConfiguration : IEntityTypeConfiguration<TipoDocumentoCompra>
{
    public void Configure(EntityTypeBuilder<TipoDocumentoCompra> builder)
    {
        builder.ToTable("tipo_documento_compra");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
               .HasColumnName("id_tipo_documento_compra");

        builder.Property(t => t.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(40)
               .IsRequired();

        builder.Property(t => t.CodigoSunat)
               .HasColumnName("codigo_sunat")
               .HasColumnType("char(2)");

        builder.Property(t => t.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(t => t.Nombre).IsUnique();
    }
}
