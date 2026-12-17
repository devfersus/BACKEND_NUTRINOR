using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Venta_.Web.Infraestructura.Persistencia;

public class ComprobanteVentaConfiguration : IEntityTypeConfiguration<ComprobanteVenta>
{
    public void Configure(EntityTypeBuilder<ComprobanteVenta> builder)
    {
        builder.ToTable("comprobante_venta");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_comprobante_venta");

        builder.Property(c => c.IdVenta)
               .HasColumnName("id_venta")
               .IsRequired();

        builder.Property(c => c.IdTipoComprobante)
               .HasColumnName("id_tipo_comprobante")
               .IsRequired();

        builder.Property(c => c.IdSerie)
               .HasColumnName("id_serie")
               .IsRequired();

        builder.Property(c => c.NumeroComprobante)
               .HasColumnName("numero_comprobante")
               .HasMaxLength(13)
               .IsRequired();

        builder.Property(c => c.FechaEmision)
               .HasColumnName("fecha_emision")
               .IsRequired();

        builder.Property(c => c.IdCliente)
               .HasColumnName("id_cliente")
               .IsRequired();

        builder.Property(c => c.DocumentoCliente)
               .HasColumnName("documento_cliente")
               .HasMaxLength(20);

        builder.Property(c => c.NombreCliente)
               .HasColumnName("nombre_cliente")
               .HasMaxLength(200);

        builder.Property(c => c.DireccionCliente)
               .HasColumnName("direccion_cliente")
               .HasMaxLength(300);

        builder.Property(c => c.EsCredito)
               .HasColumnName("es_credito")
               .IsRequired();

        builder.Property(c => c.Total)
               .HasColumnName("total")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.EstadoSunat)
               .HasColumnName("estado_sunat")
               .HasMaxLength(10)
               .IsRequired();

        builder.Property(c => c.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(c => c.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

    }
}
