using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Kardex_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Kardex_.Web.Infraestructura.Persistencia;

public class KardexConfiguration : IEntityTypeConfiguration<Kardex>
{
    public void Configure(EntityTypeBuilder<Kardex> builder)
    {
        builder.ToTable("kardex");

        builder.HasKey(k => k.Id);
        builder.Property(k => k.Id)
               .HasColumnName("id_kardex")
               .UseIdentityColumn();

        builder.Property(k => k.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(k => k.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(k => k.IdProductoLote)
               .HasColumnName("id_producto_lote");

        builder.Property(k => k.FechaHora)
               .HasColumnName("fecha_hora")
               .IsRequired();

        builder.Property(k => k.TipoMovimiento)
               .HasColumnName("tipo_movimiento")
               .HasColumnType("char(1)")
               .IsRequired();

        builder.Property(k => k.Origen)
               .HasColumnName("origen")
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(k => k.IdOrigen)
               .HasColumnName("id_origen");

        builder.Property(k => k.Descripcion)
               .HasColumnName("descripcion")
               .HasMaxLength(300);

        builder.Property(k => k.Cantidad)
               .HasColumnName("cantidad")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(k => k.PrecioCompra)
               .HasColumnName("precio_compra")
               .HasColumnType("numeric(14,6)")
               .IsRequired();

        // costo_promedio no está en la entidad → columna shadow property
        builder.Property<decimal>("CostoPromedio")
               .HasColumnName("costo_promedio")
               .HasColumnType("numeric(14,6)")
               .HasDefaultValue(0m);

        builder.Property(k => k.Saldo)
               .HasColumnName("existencia")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.HasIndex(k => k.IdProducto).HasDatabaseName("ix_kardex_producto");
        builder.HasIndex(k => k.IdAlmacen).HasDatabaseName("ix_kardex_almacen");
        builder.HasIndex(k => k.IdProductoLote).HasDatabaseName("ix_kardex_lote");
    }
}
