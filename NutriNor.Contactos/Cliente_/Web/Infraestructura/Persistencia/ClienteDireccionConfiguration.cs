using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Contactos.Cliente_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Cliente_.Web.Infraestructura.Persistencia;

public class ClienteDireccionConfiguration : IEntityTypeConfiguration<ClienteDireccion>
{
    public void Configure(EntityTypeBuilder<ClienteDireccion> builder)
    {
        builder.ToTable("cliente_direccion");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_cliente_direccion");

        builder.Property(x => x.IdCliente)
               .HasColumnName("id_cliente")
               .IsRequired();

        builder.Property(x => x.Direccion)
               .HasColumnName("direccion")
               .HasMaxLength(255)
               .IsRequired();

        builder.HasOne(x => x.ClienteNav)
               .WithMany(c => c.Direcciones)
               .HasForeignKey(x => x.IdCliente);
    }
}
