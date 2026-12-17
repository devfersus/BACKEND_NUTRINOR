using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Entidad;

namespace NutriNor.Almacen.SolicitudTraslado_.Web.Infraestructura.Persistencia;

public class DetalleSolicitudTrasladoConfiguration : IEntityTypeConfiguration<DetalleSolicitudTraslado>
{
    public void Configure(EntityTypeBuilder<DetalleSolicitudTraslado> builder)
    {
        builder.ToTable("detalle_solicitud_traslado");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
               .HasColumnName("id_detalle_solicitud");

        builder.Property(d => d.IdSolicitudTraslado)
               .HasColumnName("id_solicitud_traslado")
               .IsRequired();

        builder.Property(d => d.NumeroItem)
               .HasColumnName("numero_item")
               .IsRequired();

        builder.Property(d => d.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(d => d.IdUnidadMedida)
               .HasColumnName("id_unidad_medida")
               .IsRequired();

        builder.Property(d => d.Cantidad)
               .HasColumnName("cantidad")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.HasIndex(d => new { d.IdSolicitudTraslado, d.NumeroItem })
               .IsUnique()
               .HasDatabaseName("uq_detalle_solicitud");

        builder.HasOne(d => d.SolicitudTrasladoNav)
               .WithMany()
               .HasForeignKey(d => d.IdSolicitudTraslado);
    }
}
