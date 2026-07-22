using akademiaAPI.Models.DTOs;

namespace akademiaAPI.Services.Repositories
{
    public interface IVuePointagePresenceParSiteRepository
    {
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetAllAsync();
        Task<VuePointagePresenceParSiteDTO?> GetByIdAsync(int idPresence);

        // Filtres par �cole
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetBySiteAsync(int idSite);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetBySiteNameAsync(string nomSite);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByTypeSiteAsync(string typeSite);

        // Filtres par �l�ve
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantAsync(int idEtudiant);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantReferenceAsync(Guid referenceEtudiant);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantMatriculeAsync(string matricule);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantNameAsync(string nomEtudiant);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantGenreAsync(string genre);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByEtudiantStatutAsync(bool statut);

        // Filtres par Promotion
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByPromotionAsync(int idPromotion);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByPromotionNameAsync(string nomPromotion);

        // Filtres par Departement
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByDepartementAsync(int idDepartement);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByDepartementNameAsync(string nomDepartement);

        // Filtres par Faculte
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByFaculteAsync(int idFaculte);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByFaculteNameAsync(string nomFaculte);

        // Filtres par option
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByOptionAsync(int idOption);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByOptionNameAsync(string nomOption);

        // Filtres par tuteur
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByTuteurNameAsync(string nomTuteur);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByTuteurContactAsync(string contact);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByTuteurStatutAsync(bool statut);

        // Filtres par horaire/vacation
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByVacationAsync(int IdHoraire);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByVacationNameAsync(string nomVacation);

        // Filtres par pr�sence
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByPresenceStatutAsync(string statut);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByDateDuJourAsync(DateTime dateDuJour);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByHeureArriveeRangeAsync(TimeSpan heureDebut, TimeSpan heureFin);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByHeureDepartRangeAsync(TimeSpan heureDebut, TimeSpan heureFin);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByRetardAsync(TimeSpan heureLimite);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByAbsenceAsync();
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByPresenceAsync();

        // Filtres par localisation
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByProvinceAsync(string province);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByVilleAsync(string ville);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByCommuneAsync(string commune);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetByLocalisationRangeAsync(string latMin, string latMax, string longMin, string longMax);

        // Recherche g�n�rale
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> SearchAsync(string searchTerm);

        // Comptages
        Task<int> GetCountBySiteAsync(int idSite);
        Task<int> GetCountByPromotionAsync(int idPromotion);
        Task<int> GetCountByDepartementAsync(int idDepartement);
        Task<int> GetCountByFaculteAsync(int idFaculte);
        Task<int> GetCountByTuteurAsync(int idTuteur);
        Task<int> GetCountByVacationAsync(int IdHoraire);
        Task<int> GetCountByPresenceStatutAsync(string statut);
        Task<int> GetCountByDateRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<int> GetCountByDateDuJourAsync(DateTime dateDuJour);

        // Statistiques de pr�sence
        Task<int> GetCountPresenceBySiteAsync(int idSite, DateTime dateDuJour);
        Task<int> GetCountAbsenceBySiteAsync(int idSite, DateTime dateDuJour);
        Task<int> GetCountRetardBySiteAsync(int idSite, DateTime dateDuJour);
        Task<double> GetTauxPresenceBySiteAsync(int idSite, DateTime dateDebut, DateTime dateFin);
        Task<double> GetTauxPresenceByPromotionAsync(int idPromotion, DateTime dateDebut, DateTime dateFin);
        Task<double> GetTauxPresenceByEtudiantAsync(int idEtudiant, DateTime dateDebut, DateTime dateFin);

        // Statistiques temporelles
        Task<TimeSpan> GetMoyenneHeureArriveeBySiteAsync(int idSite, DateTime dateDuJour);
        Task<TimeSpan> GetMoyenneHeureDepartBySiteAsync(int idSite, DateTime dateDuJour);
        Task<TimeSpan> GetMoyenneHeureArriveeByPromotionAsync(int idPromotion, DateTime dateDuJour);
        Task<TimeSpan> GetMoyenneHeureDepartByPromotionAsync(int idPromotion, DateTime dateDuJour);

        // === NOUVEAUX ENDPOINTS POUR LE SUIVI PARENTAL ===

        // Suivi d�taill� par parent
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetSuiviEnfantByParentAsync(string contactParent);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetSuiviEnfantByParentAndDateAsync(string contactParent, DateTime date);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetSuiviEnfantByParentAndDateRangeAsync(string contactParent, DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetRetardsEnfantByParentAsync(string contactParent, DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetAbsencesEnfantByParentAsync(string contactParent, DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<VuePointagePresenceParSiteDTO>> GetPresencesEnfantByParentAsync(string contactParent, DateTime dateDebut, DateTime dateFin);

        // Statistiques hebdomadaires
        Task<object> GetStatistiquesHebdomadairesEnfantAsync(string contactParent, DateTime dateDebutSemaine);
        Task<object> GetStatistiquesHebdomadairesEnfantAsync(string contactParent, int semaine, int annee);

        // Statistiques mensuelles
        Task<object> GetStatistiquesMensuellesEnfantAsync(string contactParent, int mois, int annee);
        Task<object> GetStatistiquesMensuellesEnfantAsync(string contactParent, DateTime date);

        // Statistiques trimestrielles
        Task<object> GetStatistiquesTrimestriellesEnfantAsync(string contactParent, int trimestre, int annee);
        Task<object> GetStatistiquesTrimestriellesEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin);

        // Statistiques annuelles
        Task<object> GetStatistiquesAnnuellesEnfantAsync(string contactParent, int annee);

        // Moyennes et tendances
        Task<object> GetMoyennePresenceEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin);
        Task<object> GetMoyenneHeuresArriveeEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin);
        Task<object> GetMoyenneHeuresDepartEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin);
        Task<object> GetTendancePresenceEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin);

        // Alertes et notifications
        Task<object> GetAlertesRetardEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin);
        Task<object> GetAlertesAbsenceEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin);
        Task<object> GetResumeJourEnfantAsync(string contactParent, DateTime date);

        // Comparaisons
        Task<object> GetComparaisonPresenceEnfantAsync(string contactParent, DateTime periode1Debut, DateTime periode1Fin, DateTime periode2Debut, DateTime periode2Fin);
        Task<object> GetComparaisonAvecPromotionEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin);

        // Rapports d�taill�s
        Task<object> GetRapportCompletEnfantAsync(string contactParent, DateTime dateDebut, DateTime dateFin);
        Task<object> GetRapportMensuelEnfantAsync(string contactParent, int mois, int annee);
        Task<object> GetRapportTrimestrielEnfantAsync(string contactParent, int trimestre, int annee);
        
        // M�thode temporaire pour recr�er la vue
        void RecreateView();
    }
}
