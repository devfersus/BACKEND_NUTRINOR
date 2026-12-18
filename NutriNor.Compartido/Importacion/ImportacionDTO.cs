namespace NutriNor.Compartido.Importacion;

/// <summary>Filas de un Excel tal como las escribió el usuario: el servidor interpreta y valida los textos.</summary>
/// <param name="SoloValidar">true = vista previa: revisa las filas sin guardar nada.</param>
public record ImportarDTO<TFila>(List<TFila> Filas, bool SoloValidar) where TFila : IFilaImportada;

public interface IFilaImportada
{
    /// <summary>Número de fila en el Excel.</summary>
    int Fila { get; }
}

/// <param name="Estado">NUEVO, EXISTE (se omite) o ERROR (se omite).</param>
public record ResultadoFilaDTO(int Fila, string? Descripcion, string Estado, string? Mensaje);

public record ResultadoImportacionDTO(int Guardados, List<ResultadoFilaDTO> Filas);
