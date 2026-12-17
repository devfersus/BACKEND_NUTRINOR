namespace NutriNor.Compartido.Comun;

/// <summary>
/// Respuesta paginada genérica para listados.
/// </summary>
public class RespuestaPaginada<T>
{
    public List<T> Items       { get; init; } = [];
    public int     Pagina      { get; init; }
    public int     TamanoPagina{ get; init; }
    public int     Total       { get; init; }
    public int     TotalPaginas => TamanoPagina > 0 ? (int)Math.Ceiling(Total / (double)TamanoPagina) : 0;
    public bool    HaySiguiente => Pagina < TotalPaginas;
    public bool    HayAnterior  => Pagina > 1;

    public static RespuestaPaginada<T> Crear(List<T> items, int total, int pagina, int tamanoPagina)
        => new() { Items = items, Total = total, Pagina = pagina, TamanoPagina = tamanoPagina };
}
