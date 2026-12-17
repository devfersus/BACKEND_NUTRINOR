using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Catalogos_.Web.Infraestructura.Persistencia;

public class UnidadMedidaConfiguration : IEntityTypeConfiguration<UnidadMedida>
{
    public void Configure(EntityTypeBuilder<UnidadMedida> builder)
    {
        builder.ToTable("unidad_medida");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_unidad_medida")
               .UseIdentityColumn();

        builder.Property(x => x.Nombre)
               .HasColumnName("descripcion")
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(x => x.Abreviatura)
               .HasColumnName("prefijo")
               .HasMaxLength(5)
               .IsRequired();

        builder.Property(x => x.IdUnidadSunat)
               .HasColumnName("codigo_sunat")
               .HasMaxLength(5);

        builder.Property(x => x.Activo)
               .HasColumnName("activo")
               .IsRequired();

        // UnidadSunatNav referencia unidad_sunat.codigo (clave alternativa no mapeada)
        // se ignora para evitar shadow column
        builder.Ignore(x => x.UnidadSunatNav);
    }
}
