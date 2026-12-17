using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.OrdenCompra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.OrdenCompra_.Web.Infraestructura.Persistencia;

public class OrdenCompraConfiguration : IEntityTypeConfiguration<OrdenCompra>
{
    public void Configure(EntityTypeBuilder<OrdenCompra> builder)
    {
        builder.ToTable("orden_compra");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id)
               .HasColumnName("id_orden_compra")
               .ValueGeneratedOnAdd();

        builder.Property(o => o.Serie)
               .HasColumnName("serie")
               .HasMaxLength(4)
               .IsRequired();

        builder.Property(o => o.Correlativo)
               .HasColumnName("correlativo")
               .ValueGeneratedOnAdd()
               .IsRequired();

        // Columna GENERATED ALWAYS AS → solo lectura en EF
        builder.Property(o => o.NumeroComprobante)
               .HasColumnName("numero_comprobante")
               .HasMaxLength(15)
               .ValueGeneratedOnAddOrUpdate();

        builder.Property(o => o.IdProveedor)
               .HasColumnName("id_proveedor")
               .IsRequired();

        builder.Property(o => o.FechaOrden)
               .HasColumnName("fecha_orden")
               .IsRequired();

        builder.Property(o => o.IdMoneda)
               .HasColumnName("id_moneda")
               .IsRequired();

        builder.Property(o => o.TipoCambio)
               .HasColumnName("tipo_cambio")
               .HasColumnType("numeric(10,4)")
               .IsRequired();

        builder.Property(o => o.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(o => o.Observacion)
               .HasColumnName("observacion")
               .HasMaxLength(400);

        builder.Property(o => o.Subtotal)
               .HasColumnName("subtotal")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(o => o.Igv)
               .HasColumnName("igv")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(o => o.Total)
               .HasColumnName("total")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(o => o.Estado)
               .HasColumnName("estado")
               .HasMaxLength(12)
               .IsRequired();

        builder.Property(o => o.IdCompra)
               .HasColumnName("id_compra");

        builder.Property(o => o.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(o => o.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.Property(o => o.FechaEliminacion)
               .HasColumnName("fecha_eliminacion");

        builder.HasMany(o => o.Detalles)
               .WithOne(d => d.OrdenCompraNav)
               .HasForeignKey(d => d.IdOrdenCompra)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
