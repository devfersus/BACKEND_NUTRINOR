using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Entidad;

namespace NutriNor.Almacen.TomaInventario_.Web.Infraestructura.Persistencia;

public class HistorialTomaInventarioConfiguration : IEntityTypeConfiguration<HistorialTomaInventario>
{
    public void Configure(EntityTypeBuilder<HistorialTomaInventario> builder)
    {
        builder.ToTable("historial_toma_inventario");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id)
               .HasColumnName("id_historial_toma");

        builder.Property(h => h.IdTomaInventario)
               .HasColumnName("id_toma_inventario")
               .IsRequired();

        builder.Property(h => h.Accion)
               .HasColumnName("accion")
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(h => h.Descripcion)
               .HasColumnName("descripcion")
               .HasMaxLength(255)
               .IsRequired();

        builder.Property(h => h.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(h => h.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(h => h.StockAntes)
               .HasColumnName("stock_antes")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(h => h.StockDespues)
               .HasColumnName("stock_despues")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(h => h.Fecha)
               .HasColumnName("fecha")
               .IsRequired();

        builder.HasOne(h => h.TomaInventarioNav)
               .WithMany()
               .HasForeignKey(h => h.IdTomaInventario);
    }
}
