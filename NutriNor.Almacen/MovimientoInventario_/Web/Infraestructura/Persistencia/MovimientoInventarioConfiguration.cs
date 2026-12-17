using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Entidad;

namespace NutriNor.Almacen.MovimientoInventario_.Web.Infraestructura.Persistencia;

public class MovimientoInventarioConfiguration : IEntityTypeConfiguration<MovimientoInventario>
{
    public void Configure(EntityTypeBuilder<MovimientoInventario> builder)
    {
        builder.ToTable("movimiento_inventario");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
               .HasColumnName("id_movimiento_inventario");

        builder.Property(m => m.IdTipoOperacion)
               .HasColumnName("id_tipo_operacion")
               .IsRequired();

        builder.Property(m => m.IdMotivoMovimiento)
               .HasColumnName("id_motivo_movimiento");

        builder.Property(m => m.IdAlmacenOrigen)
               .HasColumnName("id_almacen_origen");

        builder.Property(m => m.IdAlmacenDestino)
               .HasColumnName("id_almacen_destino");

        builder.Property(m => m.Fecha)
               .HasColumnName("fecha")
               .IsRequired();

        builder.Property(m => m.NumeroDocumento)
               .HasColumnName("numero_documento")
               .HasMaxLength(30);

        builder.Property(m => m.Observacion)
               .HasColumnName("observacion")
               .HasMaxLength(400);

        builder.Property(m => m.Estado)
               .HasColumnName("estado")
               .HasMaxLength(10)
               .IsRequired();

        builder.Property(m => m.IdOrigen)
               .HasColumnName("id_origen");

        builder.Property(m => m.Origen)
               .HasColumnName("origen")
               .HasMaxLength(20);

        builder.Property(m => m.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(m => m.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.HasMany(m => m.Detalles)
               .WithOne(d => d.MovimientoNav)
               .HasForeignKey(d => d.IdMovimiento)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
