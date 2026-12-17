using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Entidad;

namespace NutriNor.Produccion.FormulaBalanceado_.Web.Infraestructura.Persistencia;

public class FormulaInsumoConfiguration : IEntityTypeConfiguration<FormulaInsumo>
{
    public void Configure(EntityTypeBuilder<FormulaInsumo> builder)
    {
        builder.ToTable("formula_insumo");

        builder.HasKey(i => i.IdFormulaInsumo);
        builder.Property(i => i.IdFormulaInsumo)
               .HasColumnName("id_formula_insumo")
               .UseIdentityColumn();

        builder.Property(i => i.IdFormula)
               .HasColumnName("id_formula_balanceado")
               .IsRequired();

        builder.Property(i => i.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(i => i.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(i => i.IdUnidadMedida)
               .HasColumnName("id_unidad_medida")
               .IsRequired();

        builder.Property(i => i.Cantidad)
               .HasColumnName("cantidad")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(i => i.Descripcion)
               .HasColumnName("descripcion")
               .HasMaxLength(200);
    }
}
