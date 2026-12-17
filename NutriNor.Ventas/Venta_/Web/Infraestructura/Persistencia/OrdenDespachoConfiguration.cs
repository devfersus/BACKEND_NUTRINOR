using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Venta_.Web.Infraestructura.Persistencia;

public class OrdenDespachoConfiguration : IEntityTypeConfiguration<OrdenDespacho>
{
    public void Configure(EntityTypeBuilder<OrdenDespacho> builder)
    {
        builder.ToTable("orden_despacho");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id)
               .HasColumnName("id_orden_despacho");

        builder.Property(o => o.IdVenta)
               .HasColumnName("id_venta")
               .IsRequired();

        builder.Property(o => o.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(o => o.FechaDespacho)
               .HasColumnName("fecha_despacho")
               .IsRequired();

        builder.Property(o => o.Observacion)
               .HasColumnName("observacion")
               .HasMaxLength(400);

        builder.Property(o => o.Estado)
               .HasColumnName("estado")
               .HasMaxLength(10)
               .IsRequired();

        builder.Property(o => o.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(o => o.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        // Relaciones
        builder.HasMany(o => o.Detalles)
               .WithOne(d => d.OrdenDespachoNav)
               .HasForeignKey(d => d.IdOrdenDespacho)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
