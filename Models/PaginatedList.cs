public class PaginatedList<T> : List<T>
{
    public int PageIndex { get; private set; }
    public int TotalPages { get; private set; }
    public int TotalCount { get; private set; }

    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        //El total count es para que cuente el total de objetos que le pasas, por si quieres poner cuantos registros hay en total
        TotalCount = count;
        PageIndex = pageIndex;
        // Calcula el total de paginas que tiene que hacer, si le sale impar, tira hacia arriba
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        AddRange(items);
    }
    // Son propiedades para saber si tioene que activar o desactivar el boton de anterior y siguiente, para que no peten, solo devuelven true o false
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    public static PaginatedList<T> Create(
        IQueryable<T> source, int pageIndex, int pageSize)
    {
        var count = source.Count();
        var items = source
        //Salta los registros de las paginas anteriores
            .Skip((pageIndex - 1) * pageSize)
            // Pilla solo los 5 registros siguientes (en mi caso es 5, en tu caso lo que le pongas al controlador)
            .Take(pageSize)
            .ToList();

        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }
}