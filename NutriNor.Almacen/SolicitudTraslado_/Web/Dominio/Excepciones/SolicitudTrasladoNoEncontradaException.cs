namespace NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Excepciones;

public class SolicitudTrasladoNoEncontradaException(int id)
    : Exception($"No se encontró la solicitud de traslado con id {id}.") { }
