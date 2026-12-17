using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Catalogos_.Web.Infraestructura.Persistencia;

public class TipoComprobanteConfiguration : IEntityTypeConfiguration<TipoComprobante>
{
    public void Configure(EntityTypeBuilder<TipoComprobante> builder)
    {
        builder.ToTable("tipo_comprobante");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
               .HasColumnName("id_tipo_comprobante");

        builder.Property(t => t.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(40)
               .IsRequired();

        builder.Property(t => t.CodigoSunat)
               .HasColumnName("codigo_sunat")
               .HasColumnType("char(2)");

        builder.Property(t => t.EsElectronico)
               .HasColumnName("es_electronico")
               .IsRequired();

        builder.Property(t => t.Activo)
               .HasColumnName("activo")
               .IsRequired();
    }
}
