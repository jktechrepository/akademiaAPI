using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Models.Pagination;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class EtudiantService : IEtudiantRepository
    {
        private readonly akademiaDbContext _context;
        private readonly ILogger<EtudiantService> _logger;

        public EtudiantService(akademiaDbContext context, ILogger<EtudiantService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Méthodes de base CRUD
        public async Task<IEnumerable<Etudiant>> GetAllAsync()
        {
            return await _context.Etudiants
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomComplet)
                .ToListAsync();
        }

        // 🚀 OPTIMISATION: Version paginée de GetAll
        // Gain: 99% pour les grandes listes (ex: 10,000 étudiants → charge seulement 20)
        public async Task<PagedList<Etudiant>> GetAllPagedAsync(PaginationParameters parameters)
        {
            _logger.LogInformation($"📄 Récupération page {parameters.PageNumber} (taille: {parameters.PageSize})");

            var query = _context.Etudiants
                .Include(e => e.Promotion) // Relations nécessaires
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomComplet)
                .AsNoTracking(); // Pas de tracking pour les lectures

            return await PagedList<Etudiant>.CreateAsync(query, parameters.PageNumber, parameters.PageSize);
        }

        // GetByUniversiteIdAsync
        public async Task<IEnumerable<Etudiant>> GetByUniversiteIdAsync(int idUniversite)
        {
            return await _context.Etudiants
                .Where(e => e.Statut == true)
                .Where(e => e.Promotion.Faculte.Site.Universite.IdUniversite == idUniversite) 
                .OrderBy(e => e.NomComplet)
                .ToListAsync();
        }

        public async Task<Etudiant> GetByIdAsync(int id)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(e => e.IdEtudiant == id);
        }

        public async Task<Etudiant> GetByReferenceAsync(Guid reference)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(e => e.ReferenceEtudiant == reference);
        }
        public async Task<Etudiant> GetBySerialNumberAsync(string serialNumber)
        {
            return await _context.Etudiants
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(e => e.SerialNumber == serialNumber);
        }
        public async Task<Etudiant> CreateAsync(Etudiant etudiant)
        {
            etudiant.ReferenceEtudiant = Guid.Parse(GenerateReferenceEtudiant());
            etudiant.DateCreation = DateTime.Now;
            etudiant.NomComplet = $"{etudiant.Nom} {etudiant.Postnom} {etudiant.Prenom}";
            
            _context.Etudiants.Add(etudiant);
            await _context.SaveChangesAsync();
            return etudiant;
        }

        public async Task<Etudiant> UpdateAsync(Etudiant etudiant)
        {
            var existingEtudiant = await _context.Etudiants.FindAsync(etudiant.IdEtudiant);
            if (existingEtudiant == null)
                return null;

            // Mettre à jour le nom complet
            etudiant.NomComplet = $"{etudiant.Nom} {etudiant.Postnom} {etudiant.Prenom}";

            _context.Entry(existingEtudiant).CurrentValues.SetValues(etudiant);
            await _context.SaveChangesAsync();
            return existingEtudiant;
        }

        public async Task<Etudiant> UpdateSerialNumberAsync(int id, string serialNumber)
        {
            var existingEtudiant = await _context.Etudiants.FindAsync(id);
            if (existingEtudiant == null)
                return null;

            // Mettre à jour le SerialNumber
            existingEtudiant.SerialNumber = serialNumber;
            await _context.SaveChangesAsync();
            return existingEtudiant;
        }   

        public async Task<bool> DeleteAsync(int id)
        {
            var etudiant = await _context.Etudiants.FindAsync(id);
            if (etudiant == null)
                return false;

            _context.Etudiants.Remove(etudiant);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Etudiants.AnyAsync(e => e.IdEtudiant == id);
        }

        public async Task<bool> ExistsByReferenceAsync(Guid reference)
        {
            return await _context.Etudiants.AnyAsync(e => e.ReferenceEtudiant.Equals(reference));
        }

        // Méthodes de recherche par critères
        public async Task<IEnumerable<Etudiant>> GetByPromotionAsync(int idPromotion)
        {
            return await _context.Etudiants
                .Where(e => e.IdPromotion == idPromotion)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomComplet)
                .ToListAsync();
        }
        public async Task<IEnumerable<Etudiant>> GetBySiteAsync(int idSite)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.Promotion.Faculte.Site.IdSite == idSite)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomComplet)
                .ToListAsync();
        }
        public async Task<IEnumerable<Etudiant>> GetByStatutAsync(bool statut)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.Statut == statut)
                .OrderBy(e => e.NomComplet)
                .ToListAsync();
        }

        // Méthodes pour récupérer les données associées
        public async Task<IEnumerable<Note>> GetNotesAsync(int idEtudiant)
        {
            return await _context.Notes
                .Include(n => n.Cours)
                .Include(n => n.Professeur)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.IdEtudiant == idEtudiant)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }
        public async Task<IEnumerable<Inscription>> GetInscriptionsAsync(int idEtudiant)
        {
            return await _context.Inscriptions
                .Include(i => i.Promotion)
                .Include(i => i.Site)
                .Include(i => i.AnneeAccademique)
                .Where(i => i.IdEtudiant == idEtudiant)
                .Where(e => e.Statut == true)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();
        }
        public async Task<IEnumerable<Paiement>> GetPaiementsAsync(int idEtudiant)
        {
            return await _context.Paiements
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.IdEtudiant == idEtudiant)
                .Where(e => e.Statut == true)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        //public async Task<IEnumerable<Presence>> GetPresencesAsync(int idEtudiant)
        //{
        //    return await _context.Presences
        //        .Where(p => p.IdEtudiant == idEtudiant)
        //        .OrderByDescending(p => p.DatePresence)
        //        .ToListAsync();
        //}
        public async Task<IEnumerable<Document>> GetDocumentsAsync(int idEtudiant)
        {
            return await _context.Documents
                .Include(d => d.Utilisateur)
                .Where(d => d.IdEtudiant == idEtudiant)
                .Where(e => e.Statut == true)
                .OrderByDescending(d => d.DateCreation)
                .ToListAsync();
        }

        // Méthode utilitaire pour générer une référence unique
        private string GenerateReferenceEtudiant()
        {
            return $"Etudiant-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
        public async Task<IEnumerable<Etudiant>> GetByMatriculeAsync(string matricule)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.Matricule == matricule)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }
        public async Task<IEnumerable<Etudiant>> GetByReferenceAsync(string reference)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.ReferenceEtudiant.ToString() == reference)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }
        public async Task<IEnumerable<Etudiant>> GetByGenreAsync(string genre)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.Genre == genre)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }
        public async Task<IEnumerable<Etudiant>> GetByProvinceAsync(string province)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.Province == province)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }
        public async Task<IEnumerable<Etudiant>> GetByVilleAsync(string ville)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.Ville == ville)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }
        public async Task<IEnumerable<Etudiant>> GetByCommuneAsync(string commune)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.Commune == commune)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }
        public async Task<IEnumerable<Etudiant>> GetByNationaliteAsync(string nationalite)
        {
            return await _context.Etudiants
                .Include(e => e.Promotion)
                .Where(e => e.Nationalite == nationalite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }
        public async Task<bool> ExistsByMatriculeAsync(string matricule)
        {
            return await _context.Etudiants.AnyAsync(e => e.Matricule == matricule);
        }
        public async Task<bool> ExistsByReferenceAsync(string reference)
        {
            return await _context.Etudiants.AnyAsync(e => e.ReferenceEtudiant.ToString() == reference);
        }
        public async Task<IEnumerable<PresenceEtudiants>> GetPresencesAsync(int idEtudiant)
        {
            return await _context.PresenceEtudiants
                .Include(p => p.Etudiant)
                .Include(p => p.Seance)
                .Where(p => p.IdEtudiant == idEtudiant)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }
        public async Task<bool> ToggleStatutAsync(int id)
        {
            var etudiant = await _context.Etudiants.FindAsync(id);
            if (etudiant == null)
                return false;

            etudiant.Statut = !etudiant.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
