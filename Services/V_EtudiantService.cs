using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class V_EtudiantService : IV_EtudiantRepository
    {
        private readonly akademiaDbContext _context;

        public V_EtudiantService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<V_Etudiant>> GetAllAsync()
        {
            return await _context.V_Etudiants
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<V_Etudiant> GetByIdAsync(int id)
        {
            return await _context.V_Etudiants
                .FirstOrDefaultAsync(v => v.IdEtudiant == id);
        }

        public async Task<V_Etudiant> GetByReferenceAsync(Guid reference)
        {
            return await _context.V_Etudiants
                .FirstOrDefaultAsync(v => v.ReferenceEtudiant == reference);
        }

        public async Task<V_Etudiant> GetByMatriculeAsync(string matricule)
        {
            return await _context.V_Etudiants
                .FirstOrDefaultAsync(v => v.Matricule == matricule);
        }

        public async Task<IEnumerable<V_Etudiant>> GetBySiteAsync(int idSite)
        {
            return await _context.V_Etudiants
                .Where(v => v.IdSite == idSite)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByPromotionAsync(int idPromotion)
        {
            return await _context.V_Etudiants
                .Where(v => v.IdPromotion == idPromotion)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }


        public async Task<IEnumerable<V_Etudiant>> GetByStatutAsync(bool statut)
        {
            return await _context.V_Etudiants
                .Where(v => v.Statut == statut)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByGenreAsync(string genre)
        {
            return await _context.V_Etudiants
                .Where(v => v.Genre == genre)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByNationaliteAsync(string nationalite)
        {
            return await _context.V_Etudiants
                .Where(v => v.Nationalite == nationalite)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByProvinceAsync(string province)
        {
            return await _context.V_Etudiants
                .Where(v => v.Province == province)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByVilleAsync(string ville)
        {
            return await _context.V_Etudiants
                .Where(v => v.Ville == ville)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByCommuneAsync(string commune)
        {
            return await _context.V_Etudiants
                .Where(v => v.Commune == commune)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByDateCreationAsync(DateTime date)
        {
            return await _context.V_Etudiants
                .Where(v => v.DateCreation.Date == date.Date)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByDateCreationRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.V_Etudiants
                .Where(v => v.DateCreation >= dateDebut && v.DateCreation <= dateFin)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByDateNaissanceAsync(DateTime dateNaissance)
        {
            return await _context.V_Etudiants
                .Where(v => v.DateNaissance.Date == dateNaissance.Date)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByDateNaissanceRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.V_Etudiants
                .Where(v => v.DateNaissance >= dateDebut && v.DateNaissance <= dateFin)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByNomCompletAsync(string nomComplet)
        {
            return await _context.V_Etudiants
                .Where(v => v.NomComplet.Contains(nomComplet))
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByNomAsync(string nom)
        {
            return await _context.V_Etudiants
                .Where(v => v.Nom.Contains(nom))
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByPrenomAsync(string prenom)
        {
            return await _context.V_Etudiants
                .Where(v => v.Prenom.Contains(prenom))
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByLieuNaissanceAsync(string lieuNaissance)
        {
            return await _context.V_Etudiants
                .Where(v => v.LieuNaissance.Contains(lieuNaissance))
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByDepartementAsync(int idDepartement)
        {
            return await _context.V_Etudiants
                .Where(v => v.IdDepartement == idDepartement)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByOptionAsync(int idOption)
        {
            return await _context.V_Etudiants
                .Where(v => v.IdOption == idOption)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<V_Etudiant>> GetByStatutTuteurAsync(bool statutTuteur)
        {
            return await _context.V_Etudiants
                .Where(v => v.StatutTuteur == statutTuteur)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }


        public async Task<IEnumerable<V_Etudiant>> GetByTelephoneTuteurAsync(string telephoneTuteur)
        {
            return await _context.V_Etudiants
                .Where(v => v.TelephoneTuteur == telephoneTuteur)
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.V_Etudiants.AnyAsync(v => v.IdEtudiant == id);
        }

        public async Task<bool> ExistsByReferenceAsync(Guid reference)
        {
            return await _context.V_Etudiants.AnyAsync(v => v.ReferenceEtudiant == reference);
        }

        public async Task<bool> ExistsByMatriculeAsync(string matricule)
        {
            return await _context.V_Etudiants.AnyAsync(v => v.Matricule == matricule);
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.V_Etudiants.CountAsync();
        }

        public async Task<int> GetCountBySiteAsync(int idSite)
        {
            return await _context.V_Etudiants.CountAsync(v => v.IdSite == idSite);
        }

        public async Task<int> GetCountByPromotionAsync(int idPromotion)
        {
            return await _context.V_Etudiants.CountAsync(v => v.IdPromotion == idPromotion);
        }

        public async Task<int> GetCountByTuteurAsync(int idTuteur)
        {
            return await _context.V_Etudiants.CountAsync(v => v.IdTuteur == idTuteur);
        }

        public async Task<int> GetCountByStatutAsync(bool statut)
        {
            return await _context.V_Etudiants.CountAsync(v => v.Statut == statut);
        }

        public async Task<int> GetCountByGenreAsync(string genre)
        {
            return await _context.V_Etudiants.CountAsync(v => v.Genre == genre);
        }

        public async Task<IEnumerable<V_Etudiant>> GetByTuteurNameAsync(string nomTuteur)
        {
            return await _context.V_Etudiants
                .Where(v => v.NomCompletTuteur.Contains(nomTuteur))
                .OrderByDescending(v => v.DateCreation)
                .ToListAsync();
        }
    }
}
