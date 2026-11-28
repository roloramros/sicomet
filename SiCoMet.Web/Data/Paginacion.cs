namespace SiCoMet.Web.Data;

/// <summary>
/// Paginación en memoria de los listados (ver el componente Paginador).
/// Tamaño 0 significa "Todos".
/// </summary>
public static class Paginacion
{
    public const int TamanoPorDefecto = 20;

    public static readonly int[] Tamanos = { 20, 50, 100, 0 };

    public static int TotalPaginas(int total, int tamano) =>
        tamano <= 0 || total == 0 ? 1 : (total + tamano - 1) / tamano;

    /// <summary>Lleva la página al rango válido (por ejemplo, si un filtro dejó menos filas).</summary>
    public static int Ajustar(int pagina, int total, int tamano) =>
        Math.Clamp(pagina, 1, TotalPaginas(total, tamano));

    public static List<T> Paginar<T>(this IReadOnlyList<T> filas, int pagina, int tamano)
    {
        if (tamano <= 0) return filas.ToList();
        var actual = Ajustar(pagina, filas.Count, tamano);
        return filas.Skip((actual - 1) * tamano).Take(tamano).ToList();
    }
}
