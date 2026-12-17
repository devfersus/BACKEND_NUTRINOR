using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Entidad;

namespace NutriNor.Almacen.TomaInventario_.Web.Infraestructura.Persistencia;

public class DetalleTomaInventarioConfiguration : IEntityTypeConfiguration<DetalleTomaInventario>
{
    public void Configure(EntityTypeBuilder<DetalleTomaInventario> builder)
    {
        builder.ToTable("detalle_toma_inventario");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
               .HasColumnName("id_detalle_toma");

        builder.Property(d => d.IdTomaInventario)
               .HasColumnName("id_toma_inventario")
               .IsRequired();

        builder.Property(d => d.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(d => d.StockSistema)
               .HasColumnName("stock_sistema")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(d => d.StockContado)
               .HasColumnName("stock_contado")
               .HasColumnType("numeric(12,4)");

        // Columna GENERATED ALWAYS AS (stock_contado - stock_sistema) STORED
        builder.Property(d => d.Diferencia)
               .HasColumnName("diferencia")
               .HasColumnType("numeric(12,4)")
               .ValueGeneratedOnAddOrUpdate();

        builder.Property(d => d.Ajustado)
               .HasColumnName("ajustado")
               .IsRequired();

        builder.HasOne(d => d.TomaInventarioNav)
               .WithMany()
               .HasForeignKey(d => d.IdTomaInventario);
    }
}
