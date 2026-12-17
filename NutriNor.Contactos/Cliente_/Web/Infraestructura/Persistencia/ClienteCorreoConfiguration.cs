using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Contactos.Cliente_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Cliente_.Web.Infraestructura.Persistencia;

public class ClienteCorreoConfiguration : IEntityTypeConfiguration<ClienteCorreo>
{
    public void Configure(EntityTypeBuilder<ClienteCorreo> builder)
    {
        builder.ToTable("cliente_correo");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_cliente_correo");

        builder.Property(x => x.IdCliente)
               .HasColumnName("id_cliente")
               .IsRequired();

        builder.Property(x => x.Correo)
               .HasColumnName("correo")
               .HasMaxLength(120)
               .IsRequired();

        builder.HasOne(x => x.ClienteNav)
               .WithMany(c => c.Correos)
               .HasForeignKey(x => x.IdCliente);
    }
}
