namespace akademiaAPI.Models.Pagination
{
    /// <summary>
    /// Liste paginée avec métadonnées de pagination
    /// </summary>
    /// <typeparam name="T">Type des éléments de la liste</typeparam>
    public class PagedList<T>
    {
        /// <summary>
        /// Liste des éléments de la page actuelle
        /// </summary>
        public List<T> Items { get; set; }

        /// <summary>
        /// Numéro de la page actuelle
        /// </summary>
        public int CurrentPage { get; set; }

        /// <summary>
        /// Nombre total de pages
        /// </summary>
        public int TotalPages { get; set; }

        /// <summary>
        /// Nombre d'éléments par page
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Nombre total d'éléments (toutes pages confondues)
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Indique s'il existe une page précédente
        /// </summary>
        public bool HasPrevious => CurrentPage > 1;

        /// <summary>
        /// Indique s'il existe une page suivante
        /// </summary>
        public bool HasNext => CurrentPage < TotalPages;

        /// <summary>
        /// Crée une liste paginée
        /// </summary>
        public PagedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            Items = items;
            TotalCount = count;
            PageSize = pageSize;
            CurrentPage = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        }

        /// <summary>
        /// Crée une liste paginée à partir d'une requête IQueryable
        /// </summary>
        public static async Task<PagedList<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize)
        {
            var count = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.CountAsync(source);
            var items = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(
                source.Skip((pageNumber - 1) * pageSize).Take(pageSize)
            );

            return new PagedList<T>(items, count, pageNumber, pageSize);
        }
    }
}

