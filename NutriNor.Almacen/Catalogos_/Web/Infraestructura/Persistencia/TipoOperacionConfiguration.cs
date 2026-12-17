using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Almacen.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Almacen.Catalogos_.Web.Infraestructura.Persistencia;

public class TipoOperacionConfiguration : IEntityTypeConfiguration<TipoOperacion>
{
    public void Configure(EntityTypeBuilder<TipoOperacion> builder)
    {
        builder.ToTable("tipo_operacion");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
               .HasColumnName("id_tipo_operacion");

        builder.Property(t => t.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(40)
               .IsRequired();

        builder.Property(t => t.TipoMovimiento)
               .HasColumnName("tipo_movimiento")
               .HasColumnType("char(1)")
               .IsRequired();

        builder.HasIndex(t => t.Nombre).IsUnique();
    }
}
