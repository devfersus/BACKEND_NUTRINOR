using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Producto_.Web.Infraestructura.Persistencia;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("producto");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_producto")
               .UseIdentityColumn();

        builder.Property(x => x.Descripcion)
               .HasColumnName("descripcion")
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.IdTipoProducto)
               .HasColumnName("id_tipo_producto")
               .IsRequired();

        builder.Property(x => x.IdCategoria)
               .HasColumnName("id_categoria");

        builder.Property(x => x.IdUnidadMedida)
               .HasColumnName("id_unidad_medida")
               .IsRequired();

        builder.Property(x => x.IdAlmacen)
               .HasColumnName("id_almacen");

        builder.Property(x => x.CodigoBarra)
               .HasColumnName("codigo_barras")
               .HasMaxLength(20);

        builder.Property(x => x.CodigoInterno)
               .HasColumnName("codigo_interno")
               .HasMaxLength(30);

        builder.Property(x => x.IdUnidadSunat)
               .HasColumnName("id_unidad_sunat")
               .HasMaxLength(5);
        builder.Property(x => x.AfectoIcbper)
               .HasColumnName("afecto_icbper");
        builder.Property(x => x.StockMaximo)
               .HasColumnName("stock_maximo")
               .HasColumnType("numeric(12,4)");
        // Activo = fecha_eliminacion IS NULL (columna calculada en la BD)
        builder.Property(x => x.Activo)
               .HasColumnName("activo")
               .HasComputedColumnSql("fecha_eliminacion IS NULL", stored: true);

        builder.Property(x => x.PrecioVenta)
               .HasColumnName("precio_venta")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(x => x.PrecioCompra)
               .HasColumnName("precio_compra")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(x => x.CostoPromedio)
               .HasColumnName("costo_promedio")
               .HasColumnType("numeric(14,6)")
               .IsRequired();

        builder.Property(x => x.PorcentajeGanancia)
               .HasColumnName("porcentaje_ganancia")
               .HasColumnType("numeric(8,4)")
               .IsRequired();

        builder.Property(x => x.StockMinimo)
               .HasColumnName("stock_minimo")
               .HasColumnType("numeric(12,4)");

        builder.Property(x => x.IdTipoImpuestoVenta)
               .HasColumnName("id_tipo_impuesto")
               .IsRequired();

        builder.Property(x => x.Imagen)
               .HasColumnName("imagen")
               .HasMaxLength(255);

        builder.Property(x => x.FechaRegistro)
               .HasColumnName("fecha_creacion")
               .IsRequired();

        builder.Property(x => x.FechaEliminacion)
               .HasColumnName("fecha_eliminacion");

        // Colecciones
        builder.HasMany(x => x.Lotes)
               .WithOne()
               .HasForeignKey(x => x.IdProducto)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Stocks)
               .WithOne()
               .HasForeignKey(x => x.IdProducto)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.PreciosUnidad)
               .WithOne()
               .HasForeignKey(x => x.IdProducto)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.PreciosAlmacen)
               .WithOne()
               .HasForeignKey(x => x.IdProducto)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Componentes)
               .WithOne()
               .HasForeignKey(x => x.IdProducto)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.VarianteValores)
               .WithOne()
               .HasForeignKey(x => x.IdProducto)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.HistorialPrecios)
               .WithOne()
               .HasForeignKey(x => x.IdProducto)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
