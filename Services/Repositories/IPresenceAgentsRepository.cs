using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    /// <summary>
    /// Interface pour la gestion du pointage de présence du personnel (Enseignants et Agents)
    /// </summary>
    public interface IPresenceAgentsRepository
    {
        // CRUD DE BASE
        Task<IEnumerable<PresenceAgents>> GetAllAsync();
        Task<PresenceAgents> GetByIdAsync(int id);
        Task<PresenceAgents> CreateAsync(PresenceAgents presence);
        Task<PresenceAgents> UpdateAsync(PresenceAgents presence);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

        // POINTAGE
        Task<PresenceAgents> PointerArriveeAsync(int? idEnseignant, int? idAgent, string typePersonnel, 
            DateTime datePresence, TimeSpan heureArrivee, string modePointage, int? idSite = null, 
            string? longitude = null, string? latitude = null);
        
        Task<PresenceAgents> PointerDepartAsync(int idPresence, TimeSpan heureDepart);
        
        Task<PresenceAgents> PointerBadgeAsync(string numeroBadge, DateTime datePresence, 
            TimeSpan heure, string typePointage, int? idSite = null); // typePointage: "Arrivee" ou "Depart"

        // RECHERCHES PAR PERSONNEL
        Task<IEnumerable<PresenceAgents>> GetByEnseignantAsync(int idEnseignant);
        Task<IEnumerable<PresenceAgents>> GetByAgentAsync(int idAgent);
        Task<IEnumerable<PresenceAgents>> GetByPersonnelAsync(int idPersonnel, string typePersonnel);

        // RECHERCHES PAR DATE
        Task<IEnumerable<PresenceAgents>> GetByDateAsync(DateTime date);
        Task<IEnumerable<PresenceAgents>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<PresenceAgents>> GetByMonthAsync(int mois, int annee);
        Task<IEnumerable<PresenceAgents>> GetByYearAsync(int annee);

        // RECHERCHES PAR SITE
        Task<IEnumerable<PresenceAgents>> GetBySiteAsync(int idSite);
        Task<IEnumerable<PresenceAgents>> GetBySiteAndDateAsync(int idSite, DateTime date);
        Task<IEnumerable<PresenceAgents>> GetBySiteAndDateRangeAsync(int idSite, DateTime dateDebut, DateTime dateFin);

        // RECHERCHES PAR STATUT
        Task<IEnumerable<PresenceAgents>> GetByStatutAsync(string statutPresence);
        Task<IEnumerable<PresenceAgents>> GetPresentsAsync(DateTime date, int? idSite = null);
        Task<IEnumerable<PresenceAgents>> GetAbsentsAsync(DateTime date, int? idSite = null);
        Task<IEnumerable<PresenceAgents>> GetRetardsAsync(DateTime date, int? idSite = null);
        Task<IEnumerable<PresenceAgents>> GetCongesAsync(DateTime dateDebut, DateTime dateFin);

        // VALIDATION
        Task<PresenceAgents> ValiderPresenceAsync(int idPresence, int idValidateur, string? commentaire = null);
        Task<PresenceAgents> RejeterPresenceAsync(int idPresence, int idValidateur, string motif);
        Task<IEnumerable<PresenceAgents>> GetPresencesNonValideesAsync();

        // JUSTIFICATION
        Task<PresenceAgents> JustifierAbsenceAsync(int idPresence, string motif, string? urlDocument = null);
        Task<IEnumerable<PresenceAgents>> GetAbsencesNonJustifieesAsync(DateTime dateDebut, DateTime dateFin);

        // VÉRIFICATIONS
        Task<bool> HasPointeAujourdhui(int idPersonnel, string typePersonnel);
        Task<PresenceAgents?> GetPresenceDuJourAsync(int idPersonnel, string typePersonnel, DateTime date);
        Task<bool> CanPointerAsync(int idPersonnel, string typePersonnel, DateTime date);

        // STATISTIQUES
        Task<int> CountPresentsAsync(DateTime date, int? idSite = null);
        Task<int> CountAbsentsAsync(DateTime date, int? idSite = null);
        Task<int> CountRetardsAsync(DateTime date, int? idSite = null);
        Task<Dictionary<string, int>> GetStatistiquesJourAsync(DateTime date, int? idSite = null);
        Task<Dictionary<string, int>> GetStatistiquesMoisAsync(int mois, int annee, int? idSite = null);
        Task<Dictionary<string, object>> GetStatistiquesPersonnelAsync(int idPersonnel, string typePersonnel, 
            DateTime dateDebut, DateTime dateFin);

        // RAPPORTS
        Task<IEnumerable<PresenceAgents>> GetRapportMensuelAsync(int idPersonnel, string typePersonnel, int mois, int annee);
        Task<IEnumerable<PresenceAgents>> GetRapportRetardsAsync(DateTime dateDebut, DateTime dateFin, int? idSite = null);
        Task<IEnumerable<PresenceAgents>> GetRapportAbsencesAsync(DateTime dateDebut, DateTime dateFin, int? idSite = null);
        Task<List<object>> GetRapportAssiduiteAsync(DateTime dateDebut, DateTime dateFin, int? idSite = null);

        // RECHERCHE AVANCÉE
        Task<IEnumerable<PresenceAgents>> SearchAsync(string searchTerm, DateTime? dateDebut = null, 
            DateTime? dateFin = null, int? idSite = null);
    }
}

