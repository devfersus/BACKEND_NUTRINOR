using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Catalogos_.Web.Infraestructura.Persistencia;

public class TipoImpuestoConfiguration : IEntityTypeConfiguration<TipoImpuesto>
{
    public void Configure(EntityTypeBuilder<TipoImpuesto> builder)
    {
        builder.ToTable("tipo_impuesto");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_tipo_impuesto")
               .IsRequired();

        builder.Property(x => x.Nombre)
               .HasColumnName("descripcion")
               .HasMaxLength(40)
               .IsRequired();

        builder.Property(x => x.Porcentaje)
               .HasColumnName("porcentaje")
               .HasColumnType("numeric(6,4)")
               .IsRequired();
    }
}
