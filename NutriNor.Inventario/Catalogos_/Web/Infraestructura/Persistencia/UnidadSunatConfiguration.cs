using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Catalogos_.Web.Infraestructura.Persistencia;

public class UnidadSunatConfiguration : IEntityTypeConfiguration<UnidadSunat>
{
    public void Configure(EntityTypeBuilder<UnidadSunat> builder)
    {
        builder.ToTable("unidad_sunat");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("codigo")   // KGM, NIU...: es lo que guarda unidad_medida.codigo_sunat
               .HasMaxLength(5)
               .IsRequired();

        builder.Property(x => x.Descripcion)
               .HasColumnName("descripcion")
               .HasMaxLength(60)
               .IsRequired();
    }
}
