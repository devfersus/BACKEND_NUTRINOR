namespace NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Catálogo de métodos de pago.
/// Ids fijos: 1=Efectivo, 2=Visa/MasterCard, 3=Cheque, 4=Depósito, 5=Transferencia, 6=Yape/Plin, 7=Crédito.
/// </summary>
public class MetodoPago
{
    public short  Id     { get; private set; }
    public string Nombre { get; private set; } = default!;
    public bool   Activo { get; private set; }

    private MetodoPago() { }
}
