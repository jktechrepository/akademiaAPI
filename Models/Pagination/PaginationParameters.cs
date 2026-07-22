using System.ComponentModel.DataAnnotations;

namespace akademiaAPI.Models.Pagination
{
    /// <summary>
    /// Paramètres de pagination pour les requêtes API
    /// </summary>
    public class PaginationParameters
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 20;

        /// <summary>
        /// Numéro de la page (commence à 1)
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Le numéro de page doit être supérieur ou égal à 1")]
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Nombre d'éléments par page (max 100)
        /// </summary>
        [Range(1, MaxPageSize, ErrorMessage = "La taille de la page doit être entre 1 et 100")]
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }
    }
}

