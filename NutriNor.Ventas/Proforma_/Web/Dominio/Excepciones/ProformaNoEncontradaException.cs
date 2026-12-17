namespace NutriNor.Ventas.Proforma_.Web.Dominio.Excepciones;

public class ProformaNoEncontradaException(int id)
    : Exception($"La proforma con id {id} no fue encontrada.") { }
