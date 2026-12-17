using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.Catalogos_.Web.Infraestructura.Persistencia;

public class MonedaConfiguration : IEntityTypeConfiguration<Moneda>
{
    public void Configure(EntityTypeBuilder<Moneda> builder)
    {
        builder.ToTable("moneda");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
               .HasColumnName("id_moneda");

        builder.Property(m => m.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(40)
               .IsRequired();

        builder.Property(m => m.Simbolo)
               .HasColumnName("simbolo")
               .HasMaxLength(5)
               .IsRequired();

        builder.Property(m => m.CodigoIso)
               .HasColumnName("codigo_iso")
               .HasColumnType("char(3)")
               .IsRequired();

        builder.Property(m => m.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(m => m.Nombre).IsUnique();
        builder.HasIndex(m => m.CodigoIso).IsUnique();
    }
}
