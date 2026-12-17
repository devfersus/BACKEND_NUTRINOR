using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Catalogos_.Web.Infraestructura.Persistencia;

public class TasaIcbperConfiguration : IEntityTypeConfiguration<TasaIcbper>
{
    public void Configure(EntityTypeBuilder<TasaIcbper> builder)
    {
        builder.ToTable("tasa_icbper");

        builder.HasKey(t => t.Anio);
        builder.Property(t => t.Anio)
               .HasColumnName("anio");

        builder.Property(t => t.Monto)
               .HasColumnName("monto")
               .HasColumnType("numeric(10,4)")
               .IsRequired();
    }
}
