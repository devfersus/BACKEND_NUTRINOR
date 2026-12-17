namespace NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Excepciones;

public class FormulaBalanceadoNoEncontradaException(int id)
    : Exception($"La fórmula de alimento balanceado con id {id} no fue encontrada.") { }
