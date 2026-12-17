using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Entidad;

namespace NutriNor.Almacen.SolicitudTraslado_.Web.Infraestructura.Persistencia;

public class SolicitudTrasladoConfiguration : IEntityTypeConfiguration<SolicitudTraslado>
{
    public void Configure(EntityTypeBuilder<SolicitudTraslado> builder)
    {
        builder.ToTable("solicitud_traslado");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id)
               .HasColumnName("id_solicitud_traslado");

        builder.Property(s => s.IdAlmacenOrigen)
               .HasColumnName("id_almacen_origen")
               .IsRequired();

        builder.Property(s => s.IdAlmacenDestino)
               .HasColumnName("id_almacen_destino")
               .IsRequired();

        builder.Property(s => s.FechaSolicitud)
               .HasColumnName("fecha_solicitud")
               .IsRequired();

        builder.Property(s => s.FechaAprobacion)
               .HasColumnName("fecha_aprobacion");

        builder.Property(s => s.Observacion)
               .HasColumnName("observacion")
               .HasMaxLength(400);

        builder.Property(s => s.Estado)
               .HasColumnName("estado")
               .HasMaxLength(12)
               .IsRequired();

        builder.Property(s => s.IdMovimientoInventario)
               .HasColumnName("id_movimiento_inventario");

        builder.Property(s => s.IdUsuarioSolicita)
               .HasColumnName("id_usuario_solicita");

        builder.Property(s => s.IdUsuarioAprueba)
               .HasColumnName("id_usuario_aprueba");

        builder.Property(s => s.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.HasMany(s => s.Detalles)
               .WithOne(d => d.SolicitudTrasladoNav)
               .HasForeignKey(d => d.IdSolicitudTraslado)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
