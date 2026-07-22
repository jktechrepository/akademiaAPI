using akademiaAPI.Data;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class VuePointagePresenceParSiteService : IVuePointagePresenceParSiteRepository
    {
        private readonly akademiaDbContext _context;

        public VuePointagePresenceParSiteService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetAllAsync()
        {
            return await _context.VuePointagePresenceParSite
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<VuePointagePresenceParSiteDTO?> GetByIdAsync(int idPresence)
        {
            return await _context.VuePointagePresenceParSite
                .FirstOrDefaultAsync(p => p.IdPresence == idPresence);
        }

        // Filtres par ?cole
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetBySiteAsync(int idSite)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.IdSite == idSite)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetBySiteNameAsync(string nomSite)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.NomSite.Contains(nomSite))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByTypeSiteAsync(string typeSite)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.TypeSite == typeSite)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Filtres par ?l?ve
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantAsync(int idEtudiant)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.IdEtudiant == idEtudiant)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantReferenceAsync(Guid referenceEtudiant)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.ReferenceEtudiant == referenceEtudiant)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantMatriculeAsync(string matricule)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.Matricule.Contains(matricule))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantNameAsync(string nomEtudiant)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.NomCompletFormat.Contains(nomEtudiant))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantGenreAsync(string genre)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.Genre == genre)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantStatutAsync(bool statut)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.StatutEtudiant == statut.ToString())
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Filtres par Promotion
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByPromotionAsync(int idPromotion)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.IdPromotion == idPromotion)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByPromotionNameAsync(string nomPromotion)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.NomPromotion.Contains(nomPromotion))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Filtres par Departement
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByDepartementAsync(int idDepartement)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.IdDepartement == idDepartement)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByDepartementNameAsync(string nomDepartement)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.NomDepartement.Contains(nomDepartement))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Filtres par Faculte
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByFaculteAsync(int idFaculte)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.IdFaculte == idFaculte)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByFaculteNameAsync(string nomFaculte)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.NomFaculte.Contains(nomFaculte))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Filtres par option
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByOptionAsync(int idOption)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.IdOption == idOption)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByOptionNameAsync(string nomOption)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.NomOption.Contains(nomOption))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Filtres par tuteur
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByTuteurNameAsync(string nomTuteur)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.NomTuteur.Contains(nomTuteur))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }


        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByTuteurContactAsync(string contact)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.TelephoneTuteur == contact || p.EmailTuteur == contact || p.TelephoneRepresentant == contact)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByTuteurStatutAsync(bool statut)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.StatutTuteur == statut.ToString())
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Filtres par horaire/vacation
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByVacationAsync(int IdHoraire)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.IdHoraire == IdHoraire)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByVacationNameAsync(string nomVacation)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.NomVacation.Contains(nomVacation))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Filtres par pr?sence
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByPresenceStatutAsync(string statut)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.StatutPresence == statut)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByDateDuJourAsync(DateTime dateDuJour)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.DateDuJour.Value.Date == dateDuJour.Date)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByHeureArriveeRangeAsync(TimeSpan heureDebut, TimeSpan heureFin)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.HeureArrivee >= heureDebut && p.HeureArrivee <= heureFin)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByHeureDepartRangeAsync(TimeSpan heureDebut, TimeSpan heureFin)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.HeureDepart >= heureDebut && p.HeureDepart <= heureFin)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByRetardAsync(TimeSpan heureLimite)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.HeureArrivee > heureLimite)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByAbsenceAsync()
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.StatutPresence == "Absent" || p.StatutPresence == "Absence")
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByPresenceAsync()
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present")
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Filtres par localisation
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByProvinceAsync(string province)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.ProvinceEtudiant == province || p.ProvinceSite == province)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByVilleAsync(string ville)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.VilleEtudiant == ville || p.VilleSite == ville)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByCommuneAsync(string commune)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.CommuneEtudiant == commune || p.CommuneSite == commune)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByLocalisationRangeAsync(string latMin, string latMax, string longMin, string longMax)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => !string.IsNullOrEmpty(p.Latitude) && !string.IsNullOrEmpty(p.Longitute) &&
                           p.Latitude.CompareTo(latMin) >= 0 && p.Latitude.CompareTo(latMax) <= 0 &&
                           p.Longitute.CompareTo(longMin) >= 0 && p.Longitute.CompareTo(longMax) <= 0)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Recherche g?n?rale
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> SearchAsync(string searchTerm)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.NomCompletFormat.Contains(searchTerm) ||
                           p.Matricule.Contains(searchTerm) ||
                           p.NomSite.Contains(searchTerm) ||
                           p.NomPromotion.Contains(searchTerm) ||
                           p.NomTuteur.Contains(searchTerm) ||
                           p.NomVacation.Contains(searchTerm))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Comptages
        public async Task<int> GetCountBySiteAsync(int idSite)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdSite == idSite);
        }

        public async Task<int> GetCountByPromotionAsync(int idPromotion)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdPromotion == idPromotion);
        }

        public async Task<int> GetCountByDepartementAsync(int idDepartement)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdDepartement == idDepartement);
        }

        public async Task<int> GetCountByFaculteAsync(int idFaculte)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdFaculte == idFaculte);
        }

        public async Task<int> GetCountByTuteurAsync(int idTuteur)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdTuteur == idTuteur);
        }

        public async Task<int> GetCountByVacationAsync(int IdHoraire)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdHoraire == IdHoraire);
        }

        public async Task<int> GetCountByPresenceStatutAsync(string statut)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.StatutPresence == statut);
        }

        public async Task<int> GetCountByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin);
        }

        public async Task<int> GetCountByDateDuJourAsync(DateTime dateDuJour)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.DateDuJour.Value.Date == dateDuJour.Date);
        }

        // Statistiques de pr?sence
        public async Task<int> GetCountPresenceBySiteAsync(int idSite, DateTime dateDuJour)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdSite == idSite &&
                                p.DateDuJour.Value.Date == dateDuJour.Date &&
                                (p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present"));
        }

        public async Task<int> GetCountAbsenceBySiteAsync(int idSite, DateTime dateDuJour)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdSite == idSite &&
                                p.DateDuJour.Value.Date == dateDuJour.Date &&
                                (p.StatutPresence == "Absent" || p.StatutPresence == "Absence"));
        }

        public async Task<int> GetCountRetardBySiteAsync(int idSite, DateTime dateDuJour)
        {
            return await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdSite == idSite &&
                                p.DateDuJour.Value.Date == dateDuJour.Date &&
                                p.StatutPresence == "Retard");
        }

        public async Task<double> GetTauxPresenceBySiteAsync(int idSite, DateTime dateDebut, DateTime dateFin)
        {
            var total = await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdSite == idSite &&
                                p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin);

            var presents = await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdSite == idSite &&
                                p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin &&
                                (p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present"));

            return total > 0 ? (double)presents / total * 100 : 0;
        }

        public async Task<double> GetTauxPresenceByPromotionAsync(int idPromotion, DateTime dateDebut, DateTime dateFin)
        {
            var total = await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdPromotion == idPromotion &&
                                p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin);

            var presents = await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdPromotion == idPromotion &&
                                p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin &&
                                (p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present"));

            return total > 0 ? (double)presents / total * 100 : 0;
        }

        public async Task<double> GetTauxPresenceByEtudiantAsync(int idEtudiant, DateTime dateDebut, DateTime dateFin)
        {
            var total = await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdEtudiant == idEtudiant &&
                                p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin);

            var presents = await _context.VuePointagePresenceParSite
                .CountAsync(p => p.IdEtudiant == idEtudiant &&
                                p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin &&
                                (p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present"));

            return total > 0 ? (double)presents / total * 100 : 0;
        }

        // Statistiques temporelles
        public async Task<TimeSpan> GetMoyenneHeureArriveeBySiteAsync(int idSite, DateTime dateDuJour)
        {
            var heures = await _context.VuePointagePresenceParSite
                .Where(p => p.IdSite == idSite &&
                           p.DateDuJour.Value.Date == dateDuJour.Date &&
                           p.HeureArrivee.HasValue)
                .Select(p => p.HeureArrivee.Value)
                .ToListAsync();

            if (!heures.Any()) return TimeSpan.Zero;

            var totalTicks = heures.Sum(h => h.Ticks);
            return TimeSpan.FromTicks(totalTicks / heures.Count);
        }

        public async Task<TimeSpan> GetMoyenneHeureDepartBySiteAsync(int idSite, DateTime dateDuJour)
        {
            var heures = await _context.VuePointagePresenceParSite
                .Where(p => p.IdSite == idSite &&
                           p.DateDuJour.Value.Date == dateDuJour.Date &&
                           p.HeureDepart.HasValue)
                .Select(p => p.HeureDepart.Value)
                .ToListAsync();

            if (!heures.Any()) return TimeSpan.Zero;

            var totalTicks = heures.Sum(h => h.Ticks);
            return TimeSpan.FromTicks(totalTicks / heures.Count);
        }

        public async Task<TimeSpan> GetMoyenneHeureArriveeByPromotionAsync(int idPromotion, DateTime dateDuJour)
        {
            var heures = await _context.VuePointagePresenceParSite
                .Where(p => p.IdPromotion == idPromotion &&
                           p.DateDuJour.Value.Date == dateDuJour.Date &&
                           p.HeureArrivee.HasValue)
                .Select(p => p.HeureArrivee.Value)
                .ToListAsync();

            if (!heures.Any()) return TimeSpan.Zero;

            var totalTicks = heures.Sum(h => h.Ticks);
            return TimeSpan.FromTicks(totalTicks / heures.Count);
        }

        public async Task<TimeSpan> GetMoyenneHeureDepartByPromotionAsync(int idPromotion, DateTime dateDuJour)
        {
            var heures = await _context.VuePointagePresenceParSite
                .Where(p => p.IdPromotion == idPromotion &&
                           p.DateDuJour.Value.Date == dateDuJour.Date &&
                           p.HeureDepart.HasValue)
                .Select(p => p.HeureDepart.Value)
                .ToListAsync();

            if (!heures.Any()) return TimeSpan.Zero;

            var totalTicks = heures.Sum(h => h.Ticks);
            return TimeSpan.FromTicks(totalTicks / heures.Count);
        }

        // === IMPL?MENTATION DES NOUVEAUX ENDPOINTS POUR LE SUIVI PARENTAL ===

        // Suivi d?taill? par parent
        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetSuiviEnfantByParentAsync(string contactParent)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => p.TelephoneTuteur == contactParent ||
                           p.EmailTuteur == contactParent ||
                           p.TelephoneRepresentant == contactParent)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetSuiviEnfantByParentAndDateAsync(string contactParent, DateTime date)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => (p.TelephoneTuteur == contactParent ||
                           p.EmailTuteur == contactParent ||
                           p.TelephoneRepresentant == contactParent) &&
                           p.DateDuJour.Value.Date == date.Date)
                .OrderBy(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetSuiviEnfantByParentAndDateRangeAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => (p.TelephoneTuteur == contactParent ||
                           p.EmailTuteur == contactParent ||
                           p.TelephoneRepresentant == contactParent) &&
                           p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin)
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetRetardsEnfantByParentAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => (p.TelephoneTuteur == contactParent ||
                           p.EmailTuteur == contactParent ||
                           p.TelephoneRepresentant == contactParent) &&
                           p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin &&
                           p.StatutPresence == "Retard")
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetAbsencesEnfantByParentAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => (p.TelephoneTuteur == contactParent ||
                           p.EmailTuteur == contactParent ||
                           p.TelephoneRepresentant == contactParent) &&
                           p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin &&
                           (p.StatutPresence == "Absent" || p.StatutPresence == "Absence"))
                .OrderByDescending(p => p.DateDuJour)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetPresencesEnfantByParentAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            return await _context.VuePointagePresenceParSite
                .Where(p => (p.TelephoneTuteur == contactParent ||
                           p.EmailTuteur == contactParent ||
                           p.TelephoneRepresentant == contactParent) &&
                           p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin &&
                           (p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present"))
                .OrderByDescending(p => p.DateDuJour)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        // Statistiques hebdomadaires
        public async Task<object> GetStatistiquesHebdomadairesEnfantAsync(string contactParent, DateTime dateDebutSemaine)
        {
            var dateFinSemaine = dateDebutSemaine.AddDays(6);
            var presences = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebutSemaine, dateFinSemaine);

            var total = presences.Count();
            var presents = presences.Count(p => p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present");
            var absents = presences.Count(p => p.StatutPresence == "Absent" || p.StatutPresence == "Absence");
            var retards = presences.Count(p => p.StatutPresence == "Retard");

            var tauxPresence = total > 0 ? (double)presents / total * 100 : 0;

            var heuresArrivee = presences.Where(p => p.HeureArrivee.HasValue).Select(p => p.HeureArrivee.Value).ToList();
            var moyenneArrivee = heuresArrivee.Any() ? TimeSpan.FromTicks(heuresArrivee.Sum(h => h.Ticks) / heuresArrivee.Count) : TimeSpan.Zero;

            var heuresDepart = presences.Where(p => p.HeureDepart.HasValue).Select(p => p.HeureDepart.Value).ToList();
            var moyenneDepart = heuresDepart.Any() ? TimeSpan.FromTicks(heuresDepart.Sum(h => h.Ticks) / heuresDepart.Count) : TimeSpan.Zero;

            return new
            {
                Periode = new { Debut = dateDebutSemaine, Fin = dateFinSemaine },
                TotalJours = total,
                Presences = presents,
                Absences = absents,
                Retards = retards,
                TauxPresence = Math.Round(tauxPresence, 2),
                MoyenneHeureArrivee = moyenneArrivee.ToString(@"hh\:mm"),
                MoyenneHeureDepart = moyenneDepart.ToString(@"hh\:mm"),
                Details = presences.Select(p => new
                {
                    Date = p.DateDuJour?.ToString("dd/MM/yyyy"),
                    Statut = p.StatutPresence,
                    HeureArrivee = p.HeureArrivee?.ToString(@"hh\:mm"),
                    HeureDepart = p.HeureDepart?.ToString(@"hh\:mm"),
                    Enfant = p.NomCompletFormat,
                    Promotion = p.NomPromotion
                })
            };
        }

        public async Task<object> GetStatistiquesHebdomadairesEnfantAsync(string contactParent, int semaine, int annee)
        {
            var dateDebut = GetDateDebutSemaine(semaine, annee);
            return await GetStatistiquesHebdomadairesEnfantAsync(contactParent, dateDebut);
        }

        // Statistiques mensuelles
        public async Task<object> GetStatistiquesMensuellesEnfantAsync(string contactParent, int mois, int annee)
        {
            var dateDebut = new DateTime(annee, mois, 1);
            var dateFin = dateDebut.AddMonths(1).AddDays(-1);
            var presences = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);

            var total = presences.Count();
            var presents = presences.Count(p => p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present");
            var absents = presences.Count(p => p.StatutPresence == "Absent" || p.StatutPresence == "Absence");
            var retards = presences.Count(p => p.StatutPresence == "Retard");

            var tauxPresence = total > 0 ? (double)presents / total * 100 : 0;

            // Statistiques par semaine
            var semaines = new List<object>();
            var dateCourante = dateDebut;
            while (dateCourante <= dateFin)
            {
                var statsSemaine = await GetStatistiquesHebdomadairesEnfantAsync(contactParent, dateCourante);
                semaines.Add(statsSemaine);
                dateCourante = dateCourante.AddDays(7);
            }

            return new
            {
                Periode = new { Mois = mois, Annee = annee, Debut = dateDebut, Fin = dateFin },
                TotalJours = total,
                Presences = presents,
                Absences = absents,
                Retards = retards,
                TauxPresence = Math.Round(tauxPresence, 2),
                StatistiquesParSemaine = semaines
            };
        }

        public async Task<object> GetStatistiquesMensuellesEnfantAsync(string contactParent, DateTime date)
        {
            return await GetStatistiquesMensuellesEnfantAsync(contactParent, date.Month, date.Year);
        }

        // Statistiques trimestrielles
        public async Task<object> GetStatistiquesTrimestriellesEnfantAsync(string contactParent, int trimestre, int annee)
        {
            var (dateDebut, dateFin) = GetDatesTrimestre(trimestre, annee);
            var presences = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);

            var total = presences.Count();
            var presents = presences.Count(p => p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present");
            var absents = presences.Count(p => p.StatutPresence == "Absent" || p.StatutPresence == "Absence");
            var retards = presences.Count(p => p.StatutPresence == "Retard");

            var tauxPresence = total > 0 ? (double)presents / total * 100 : 0;

            return new
            {
                Periode = new { Trimestre = trimestre, Annee = annee, Debut = dateDebut, Fin = dateFin },
                TotalJours = total,
                Presences = presents,
                Absences = absents,
                Retards = retards,
                TauxPresence = Math.Round(tauxPresence, 2)
            };
        }

        public async Task<object> GetStatistiquesTrimestriellesEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            var presences = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);

            var total = presences.Count();
            var presents = presences.Count(p => p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present");
            var absents = presences.Count(p => p.StatutPresence == "Absent" || p.StatutPresence == "Absence");
            var retards = presences.Count(p => p.StatutPresence == "Retard");

            var tauxPresence = total > 0 ? (double)presents / total * 100 : 0;

            return new
            {
                Periode = new { Debut = dateDebut, Fin = dateFin },
                TotalJours = total,
                Presences = presents,
                Absences = absents,
                Retards = retards,
                TauxPresence = Math.Round(tauxPresence, 2)
            };
        }

        // Statistiques annuelles
        public async Task<object> GetStatistiquesAnnuellesEnfantAsync(string contactParent, int annee)
        {
            var dateDebut = new DateTime(annee, 1, 1);
            var dateFin = new DateTime(annee, 12, 31);
            var presences = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);

            var total = presences.Count();
            var presents = presences.Count(p => p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present");
            var absents = presences.Count(p => p.StatutPresence == "Absent" || p.StatutPresence == "Absence");
            var retards = presences.Count(p => p.StatutPresence == "Retard");

            var tauxPresence = total > 0 ? (double)presents / total * 100 : 0;

            // Statistiques par mois
            var mois = new List<object>();
            for (int m = 1; m <= 12; m++)
            {
                var statsMois = await GetStatistiquesMensuellesEnfantAsync(contactParent, m, annee);
                mois.Add(statsMois);
            }

            return new
            {
                Annee = annee,
                TotalJours = total,
                Presences = presents,
                Absences = absents,
                Retards = retards,
                TauxPresence = Math.Round(tauxPresence, 2),
                StatistiquesParMois = mois
            };
        }

        // Moyennes et tendances
        public async Task<object> GetMoyennePresenceEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            var presences = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);

            var total = presences.Count();
            var presents = presences.Count(p => p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present");
            var tauxPresence = total > 0 ? (double)presents / total * 100 : 0;

            return new
            {
                Periode = new { Debut = dateDebut, Fin = dateFin },
                TotalJours = total,
                Presences = presents,
                TauxPresence = Math.Round(tauxPresence, 2)
            };
        }

        public async Task<object> GetMoyenneHeuresArriveeEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            var presences = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);
            var heuresArrivee = presences.Where(p => p.HeureArrivee.HasValue).Select(p => p.HeureArrivee.Value).ToList();

            if (!heuresArrivee.Any()) return new { Message = "Aucune donn?e d'heure d'arriv?e disponible" };

            var moyenne = TimeSpan.FromTicks(heuresArrivee.Sum(h => h.Ticks) / heuresArrivee.Count);
            var plusTot = heuresArrivee.Min();
            var plusTard = heuresArrivee.Max();

            return new
            {
                Periode = new { Debut = dateDebut, Fin = dateFin },
                NombreJours = heuresArrivee.Count,
                MoyenneArrivee = moyenne.ToString(@"hh\:mm"),
                PlusTot = plusTot.ToString(@"hh\:mm"),
                PlusTard = plusTard.ToString(@"hh\:mm")
            };
        }

        public async Task<object> GetMoyenneHeuresDepartEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            var presences = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);
            var heuresDepart = presences.Where(p => p.HeureDepart.HasValue).Select(p => p.HeureDepart.Value).ToList();

            if (!heuresDepart.Any()) return new { Message = "Aucune donn?e d'heure de d?part disponible" };

            var moyenne = TimeSpan.FromTicks(heuresDepart.Sum(h => h.Ticks) / heuresDepart.Count);
            var plusTot = heuresDepart.Min();
            var plusTard = heuresDepart.Max();

            return new
            {
                Periode = new { Debut = dateDebut, Fin = dateFin },
                NombreJours = heuresDepart.Count,
                MoyenneDepart = moyenne.ToString(@"hh\:mm"),
                PlusTot = plusTot.ToString(@"hh\:mm"),
                PlusTard = plusTard.ToString(@"hh\:mm")
            };
        }

        public async Task<object> GetTendancePresenceEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            var presences = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);

            // Grouper par semaine pour voir la tendance
            var tendance = presences
                .GroupBy(p => p.DateDuJour.Value.AddDays(-(int)p.DateDuJour.Value.DayOfWeek))
                .Select(g => new
                {
                    Semaine = g.Key.ToString("dd/MM/yyyy"),
                    Total = g.Count(),
                    Presences = g.Count(p => p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present"),
                    Taux = g.Count() > 0 ? Math.Round((double)g.Count(p => p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present") / g.Count() * 100, 2) : 0
                })
                .OrderBy(x => x.Semaine)
                .ToList();

            return new
            {
                Periode = new { Debut = dateDebut, Fin = dateFin },
                Tendance = tendance
            };
        }

        // Alertes et notifications
        public async Task<object> GetAlertesRetardEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            var retards = await GetRetardsEnfantByParentAsync(contactParent, dateDebut, dateFin);

            return new
            {
                Periode = new { Debut = dateDebut, Fin = dateFin },
                NombreRetards = retards.Count(),
                Retards = retards.Select(r => new
                {
                    Date = r.DateDuJour?.ToString("dd/MM/yyyy"),
                    HeureArrivee = r.HeureArrivee?.ToString(@"hh\:mm"),
                    Enfant = r.NomCompletFormat,
                    Promotion = r.NomPromotion
                })
            };
        }

        public async Task<object> GetAlertesAbsenceEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            var absences = await GetAbsencesEnfantByParentAsync(contactParent, dateDebut, dateFin);

            return new
            {
                Periode = new { Debut = dateDebut, Fin = dateFin },
                NombreAbsences = absences.Count(),
                Absences = absences.Select(a => new
                {
                    Date = a.DateDuJour?.ToString("dd/MM/yyyy"),
                    Enfant = a.NomCompletFormat,
                    Promotion = a.NomPromotion
                })
            };
        }

        public async Task<object> GetResumeJourEnfantAsync(string contactParent, DateTime date)
        {
            var presences = await GetSuiviEnfantByParentAndDateAsync(contactParent, date);

            if (!presences.Any()) return new { Message = "Aucune donn?e pour cette date" };

            var presence = presences.First();

            return new
            {
                Date = date.ToString("dd/MM/yyyy"),
                Enfant = presence.NomCompletFormat,
                Promotion = presence.NomPromotion,
                Statut = presence.StatutPresence,
                HeureArrivee = presence.HeureArrivee?.ToString(@"hh\:mm"),
                HeureDepart = presence.HeureDepart?.ToString(@"hh\:mm"),
                Site = presence.NomSite
            };
        }

        // Comparaisons
        public async Task<object> GetComparaisonPresenceEnfantAsync(string contactParent, DateTime periode1Debut, DateTime periode1Fin, DateTime periode2Debut, DateTime periode2Fin)
        {
            var stats1 = await GetMoyennePresenceEnfantAsync(contactParent, periode1Debut, periode1Fin);
            var stats2 = await GetMoyennePresenceEnfantAsync(contactParent, periode2Debut, periode2Fin);

            return new
            {
                Periode1 = new { Debut = periode1Debut, Fin = periode1Fin, Statistiques = stats1 },
                Periode2 = new { Debut = periode2Debut, Fin = periode2Fin, Statistiques = stats2 }
            };
        }

        public async Task<object> GetComparaisonAvecPromotionEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            var presencesEnfant = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);

            if (!presencesEnfant.Any()) return new { Message = "Aucune donn?e pour cet enfant" };

            var Promotion = presencesEnfant.First().IdPromotion;
            var presencesPromotion = await _context.VuePointagePresenceParSite
                .Where(p => p.IdPromotion == Promotion && p.DateDuJour >= dateDebut && p.DateDuJour <= dateFin)
                .ToListAsync();

            var statsEnfant = await GetMoyennePresenceEnfantAsync(contactParent, dateDebut, dateFin);

            var totalPromotion = presencesPromotion.Count();
            var presentsPromotion = presencesPromotion.Count(p => p.StatutPresence == "Pr?sent" || p.StatutPresence == "Present");
            var tauxPromotion = totalPromotion > 0 ? (double)presentsPromotion / totalPromotion * 100 : 0;

            return new
            {
                Periode = new { Debut = dateDebut, Fin = dateFin },
                Enfant = statsEnfant,
                Promotion = new
                {
                    TotalJours = totalPromotion,
                    Presences = presentsPromotion,
                    TauxPresence = Math.Round(tauxPromotion, 2)
                }
            };
        }

        // Rapports d?taill?s
        public async Task<object> GetRapportCompletEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin)
        {
            var presences = await GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);

            if (!presences.Any()) return new { Message = "Aucune donn?e pour cette p?riode" };

            var enfant = presences.First();
            var stats = await GetMoyennePresenceEnfantAsync(contactParent, dateDebut, dateFin);
            var moyennesArrivee = await GetMoyenneHeuresArriveeEnfantAsync(contactParent, dateDebut, dateFin);
            var moyennesDepart = await GetMoyenneHeuresDepartEnfantAsync(contactParent, dateDebut, dateFin);
            var retards = await GetAlertesRetardEnfantAsync(contactParent, dateDebut, dateFin);
            var absences = await GetAlertesAbsenceEnfantAsync(contactParent, dateDebut, dateFin);

            return new
            {
                InFormationsEnfant = new
                {
                    Nom = enfant.NomCompletFormat,
                    Promotion = enfant.NomPromotion,
                    Site = enfant.NomSite
                },
                Periode = new { Debut = dateDebut, Fin = dateFin },
                Statistiques = stats,
                MoyennesHeures = new
                {
                    Arrivee = moyennesArrivee,
                    Depart = moyennesDepart
                },
                Alertes = new
                {
                    Retards = retards,
                    Absences = absences
                },
                Details = presences.Select(p => new
                {
                    Date = p.DateDuJour?.ToString("dd/MM/yyyy"),
                    Statut = p.StatutPresence,
                    HeureArrivee = p.HeureArrivee?.ToString(@"hh\:mm"),
                    HeureDepart = p.HeureDepart?.ToString(@"hh\:mm")
                })
            };
        }

        public async Task<object> GetRapportMensuelEnfantAsync(string contactParent, int mois, int annee)
        {
            return await GetStatistiquesMensuellesEnfantAsync(contactParent, mois, annee);
        }

        public async Task<object> GetRapportTrimestrielEnfantAsync(string contactParent, int trimestre, int annee)
        {
            return await GetStatistiquesTrimestriellesEnfantAsync(contactParent, trimestre, annee);
        }

        // M?thodes utilitaires priv?es
        private DateTime GetDateDebutSemaine(int semaine, int annee)
        {
            var date = new DateTime(annee, 1, 1);
            date = date.AddDays((semaine - 1) * 7);
            return date.AddDays(-(int)date.DayOfWeek);
        }

        private (DateTime debut, DateTime fin) GetDatesTrimestre(int trimestre, int annee)
        {
            var debut = new DateTime(annee, (trimestre - 1) * 3 + 1, 1);
            var fin = debut.AddMonths(3).AddDays(-1);
            return (debut, fin);
        }

        // M?thode temporaire pour recr?er la vue
        public void RecreateView()
        {
            _context.CreateViewVuePointagePresenceParSite();
        }
    }
}
