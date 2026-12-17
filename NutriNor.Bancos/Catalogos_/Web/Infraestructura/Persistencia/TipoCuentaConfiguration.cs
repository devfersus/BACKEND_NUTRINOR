using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.Catalogos_.Web.Infraestructura.Persistencia;

public class TipoCuentaConfiguration : IEntityTypeConfiguration<TipoCuenta>
{
    public void Configure(EntityTypeBuilder<TipoCuenta> builder)
    {
        builder.ToTable("tipo_cuenta");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
               .HasColumnName("id_tipo_cuenta");

        builder.Property(t => t.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(40)
               .IsRequired();

        builder.HasIndex(t => t.Nombre).IsUnique();
    }
}
