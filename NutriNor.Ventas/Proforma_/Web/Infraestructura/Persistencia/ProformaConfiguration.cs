using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Proforma_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Proforma_.Web.Infraestructura.Persistencia;

public class ProformaConfiguration : IEntityTypeConfiguration<Proforma>
{
    public void Configure(EntityTypeBuilder<Proforma> builder)
    {
        builder.ToTable("proforma");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
               .HasColumnName("id_proforma");

        builder.Property(p => p.IdSerie)
               .HasColumnName("id_serie")
               .IsRequired();

        builder.Property(p => p.Serie)
               .HasColumnName("serie")
               .HasMaxLength(4)
               .IsRequired();

        builder.Property(p => p.Numero)
               .HasColumnName("numero");

        // GENERATED ALWAYS AS → solo lectura
        builder.Property(p => p.NumeroProforma)
               .HasColumnName("numero_proforma")
               .HasMaxLength(13)
               .HasComputedColumnSql("serie || '-' || lpad(COALESCE(numero,0)::text, 8, '0')", stored: true)
               .ValueGeneratedOnAddOrUpdate();

        builder.Property(p => p.IdCliente)
               .HasColumnName("id_cliente")
               .IsRequired();

        builder.Property(p => p.IdMoneda)
               .HasColumnName("id_moneda")
               .IsRequired();

        builder.Property(p => p.FechaEmision)
               .HasColumnName("fecha_emision")
               .IsRequired();

        builder.Property(p => p.FechaExpiracion)
               .HasColumnName("fecha_expiracion");

        builder.Property(p => p.Observacion)
               .HasColumnName("observacion");

        builder.Property(p => p.IgvIncluido)
               .HasColumnName("igv_incluido")
               .IsRequired();

        builder.Property(p => p.TipoImpresion)
               .HasColumnName("tipo_impresion")
               .HasMaxLength(6)
               .IsRequired();

        builder.Property(p => p.Subtotal)
               .HasColumnName("subtotal")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(p => p.Igv)
               .HasColumnName("igv")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(p => p.Total)
               .HasColumnName("total")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(p => p.Estado)
               .HasColumnName("estado")
               .HasMaxLength(10)
               .IsRequired();

        builder.Property(p => p.IdVenta)
               .HasColumnName("id_venta");

        builder.Property(p => p.ArchivoAdjunto)
               .HasColumnName("archivo_adjunto")
               .HasMaxLength(255);

        builder.Property(p => p.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(p => p.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.Property(p => p.FechaEliminacion)
               .HasColumnName("fecha_eliminacion");

        // Relaciones
        builder.HasMany(p => p.Detalles)
               .WithOne(d => d.ProformaNav)
               .HasForeignKey(d => d.IdProforma)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
