using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Infraestructura.Persistencia;

public class MovimientoFinancieroConfiguration : IEntityTypeConfiguration<MovimientoFinanciero>
{
    public void Configure(EntityTypeBuilder<MovimientoFinanciero> builder)
    {
        builder.ToTable("movimiento_financiero");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
               .HasColumnName("id_movimiento_financiero");

        builder.Property(m => m.EsIngreso)
               .HasColumnName("es_ingreso")
               .IsRequired();

        builder.Property(m => m.IdCuenta)
               .HasColumnName("id_cuenta");

        builder.Property(m => m.IdConcepto)
               .HasColumnName("id_concepto")
               .IsRequired();

        builder.Property(m => m.IdMetodoPago)
               .HasColumnName("id_metodo_pago")
               .IsRequired();

        builder.Property(m => m.IdMoneda)
               .HasColumnName("id_moneda")
               .IsRequired();

        builder.Property(m => m.TipoCambio)
               .HasColumnName("tipo_cambio")
               .HasColumnType("numeric(10,4)")
               .IsRequired();

        builder.Property(m => m.Monto)
               .HasColumnName("monto")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(m => m.Fecha)
               .HasColumnName("fecha")
               .IsRequired();

        builder.Property(m => m.IdCliente)
               .HasColumnName("id_cliente");

        builder.Property(m => m.IdProveedor)
               .HasColumnName("id_proveedor");

        builder.Property(m => m.Glosa)
               .HasColumnName("glosa")
               .HasMaxLength(200);

        builder.Property(m => m.Descripcion)
               .HasColumnName("descripcion");

        builder.Property(m => m.TipoRecibo)
               .HasColumnName("tipo_recibo")
               .HasMaxLength(20);

        builder.Property(m => m.NumeroRecibo)
               .HasColumnName("numero_recibo")
               .HasMaxLength(20);

        builder.Property(m => m.IdVenta)
               .HasColumnName("id_venta");

        builder.Property(m => m.IdCompra)
               .HasColumnName("id_compra");

        builder.Property(m => m.IdCaja)
               .HasColumnName("id_caja");

        builder.Property(m => m.IdTransferencia)
               .HasColumnName("id_transferencia");

        builder.Property(m => m.IdLetraCredito)
               .HasColumnName("id_letra_credito");

        builder.Property(m => m.Eliminado)
               .HasColumnName("eliminado")
               .IsRequired();

        builder.Property(m => m.FechaEliminacion)
               .HasColumnName("fecha_eliminacion");

        builder.Property(m => m.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.Property(m => m.IdUsuario)
               .HasColumnName("id_usuario");
    }
}
