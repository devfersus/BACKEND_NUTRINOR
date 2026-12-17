using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Catalogos_.Web.Infraestructura.Persistencia;

public class VarianteValorConfiguration : IEntityTypeConfiguration<VarianteValor>
{
    public void Configure(EntityTypeBuilder<VarianteValor> builder)
    {
        builder.ToTable("variante_valor");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_variante_valor")
               .UseIdentityColumn();

        builder.Property(x => x.IdVariante)
               .HasColumnName("id_variante")
               .IsRequired();

        builder.Property(x => x.Valor)
               .HasColumnName("nombre")
               .HasMaxLength(40)
               .IsRequired();

        builder.HasIndex(x => new { x.IdVariante, x.Valor }).IsUnique();

        builder.HasOne(x => x.VarianteNav)
               .WithMany()
               .HasForeignKey(x => x.IdVariante);
    }
}
