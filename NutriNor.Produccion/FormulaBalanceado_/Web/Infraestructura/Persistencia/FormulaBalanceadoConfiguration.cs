using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Entidad;

namespace NutriNor.Produccion.FormulaBalanceado_.Web.Infraestructura.Persistencia;

public class FormulaBalanceadoConfiguration : IEntityTypeConfiguration<FormulaBalanceado>
{
    public void Configure(EntityTypeBuilder<FormulaBalanceado> builder)
    {
        builder.ToTable("formula_balanceado");

        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id)
               .HasColumnName("id_formula_balanceado")
               .UseIdentityColumn();

        builder.Property(f => f.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(120)
               .IsRequired();

        builder.Property(f => f.Descripcion)
               .HasColumnName("descripcion")
               .HasMaxLength(400);

        builder.Property(f => f.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(f => f.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.Property(f => f.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.HasMany(f => f.Insumos)
               .WithOne(i => i.FormulaNav)
               .HasForeignKey(i => i.IdFormula)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
