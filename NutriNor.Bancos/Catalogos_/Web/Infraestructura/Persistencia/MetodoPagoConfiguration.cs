using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.Catalogos_.Web.Infraestructura.Persistencia;

public class MetodoPagoConfiguration : IEntityTypeConfiguration<MetodoPago>
{
    public void Configure(EntityTypeBuilder<MetodoPago> builder)
    {
        builder.ToTable("metodo_pago");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
               .HasColumnName("id_metodo_pago");

        builder.Property(m => m.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(40)
               .IsRequired();

        builder.Property(m => m.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(m => m.Nombre).IsUnique();
    }
}
