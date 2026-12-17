namespace NutriNor.Compartido.Comun;

/// <summary>
/// Parámetros base de paginación, ordenamiento y búsqueda de texto.
/// </summary>
public class FiltroPaginado
{
    private int _pagina      = 1;
    private int _tamanoPagina = 20;

    public int    Pagina       { get => _pagina;       set => _pagina       = value < 1 ? 1 : value; }
    public int    TamanoPagina { get => _tamanoPagina; set => _tamanoPagina = value < 1 ? 20 : value > 100 ? 100 : value; }
    public string? Busqueda   { get; set; }
    public string? Estado     { get; set; }
    public string? OrdenarPor { get; set; }
    public bool   Descendente { get; set; } = false;

    public int Saltar => (Pagina - 1) * TamanoPagina;
}
