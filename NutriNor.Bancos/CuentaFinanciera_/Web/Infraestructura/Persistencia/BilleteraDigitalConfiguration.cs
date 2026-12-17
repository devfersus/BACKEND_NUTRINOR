using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.CuentaFinanciera_.Web.Infraestructura.Persistencia;

public class BilleteraDigitalConfiguration : IEntityTypeConfiguration<BilleteraDigital>
{
    public void Configure(EntityTypeBuilder<BilleteraDigital> builder)
    {
        builder.ToTable("billetera_digital");

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
               .HasColumnName("id_billetera_digital");

        builder.Property(b => b.IdCuenta)
               .HasColumnName("id_cuenta")
               .IsRequired();

        builder.Property(b => b.NumeroCelular)
               .HasColumnName("numero_celular")
               .HasMaxLength(15)
               .IsRequired();

        builder.Property(b => b.Titular)
               .HasColumnName("titular")
               .HasMaxLength(120);

        builder.HasIndex(b => b.IdCuenta).IsUnique();
    }
}
