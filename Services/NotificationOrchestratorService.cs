using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service orchestrateur pour envoyer des notifications via tous les canaux disponibles
    /// en respectant les préférences utilisateur
    /// </summary>
    public class NotificationOrchestratorService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IFirebaseNotificationService _firebaseService;
        private readonly ISignalRNotificationService _signalRService;
        private readonly INotificationPreferenceRepository _preferenceRepository;
        private readonly ICoursPromotionRepository _coursPromotionRepository;
        private readonly IEtudiantRepository _etudiantRepository;
        private readonly akademiaDbContext _context;
        private readonly ILogger<NotificationOrchestratorService> _logger;

        public NotificationOrchestratorService(
            INotificationRepository notificationRepository,
            IFirebaseNotificationService firebaseService,
            ISignalRNotificationService signalRService,
            INotificationPreferenceRepository preferenceRepository,
            ICoursPromotionRepository coursPromotionRepository,
            IEtudiantRepository etudiantRepository,
            akademiaDbContext context,
            ILogger<NotificationOrchestratorService> logger)
        {
            _notificationRepository = notificationRepository;
            _firebaseService = firebaseService;
            _signalRService = signalRService;
            _preferenceRepository = preferenceRepository;
            _coursPromotionRepository = coursPromotionRepository;
            _etudiantRepository = etudiantRepository;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Envoie une notification à un utilisateur via tous les canaux activés
        /// </summary>
        public async Task<bool> SendNotificationAsync(
            int idDestinataire,
            string titre,
            string contenu,
            string typeNotification,
            int? idExpediteur = null,
            Dictionary<string, string>? donnees = null,
            string? lienAction = null,
            string? icone = null)
        {
            try
            {
                // Créer la notification en BDD (in-app)
                var notification = new Notification
                {
                    Titre = titre,
                    Contenu = contenu,
                    TypeNotification = typeNotification,
                    IdDestinataire = idDestinataire,
                    IdExpediteur = idExpediteur,
                    LienAction = lienAction,
                    Icone = icone,
                    EstLue = false,
                    EstActive = true,
                    Statut = true
                };

                // Vérifier les préférences pour chaque canal
                bool shouldSendBDD = await _preferenceRepository.ShouldSendNotificationAsync(
                    idDestinataire, typeNotification, "bdd");
                bool shouldSendPush = await _preferenceRepository.ShouldSendNotificationAsync(
                    idDestinataire, typeNotification, "push");
                bool shouldSendSignalR = await _preferenceRepository.ShouldSendNotificationAsync(
                    idDestinataire, typeNotification, "signalr");

                // Envoyer via BDD (in-app) - toujours créer en BDD pour l'historique
                if (shouldSendBDD)
                {
                    try
                    {
                        await _notificationRepository.CreateAsync(notification);
                        _logger.LogInformation("Notification créée en BDD pour l'utilisateur {UserId}", idDestinataire);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Erreur lors de la création de la notification en BDD");
                    }
                }

                // Envoyer via SignalR (temps réel web)
                if (shouldSendSignalR)
                {
                    try
                    {
                        await _signalRService.SendNotificationToUserAsync(idDestinataire, notification);
                        _logger.LogInformation("Notification envoyée via SignalR à l'utilisateur {UserId}", idDestinataire);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Erreur lors de l'envoi de la notification via SignalR");
                    }
                }

                // Envoyer via Firebase FCM (push mobile)
                if (shouldSendPush)
                {
                    try
                    {
                        var success = await _firebaseService.EnvoyerNotificationAUtilisateurAsync(
                            idDestinataire,
                            titre,
                            contenu,
                            donnees);
                        
                        if (success)
                        {
                            _logger.LogInformation("Notification envoyée via FCM à l'utilisateur {UserId}", idDestinataire);
                        }
                        else
                        {
                            _logger.LogWarning("Aucun device actif trouvé pour l'utilisateur {UserId}", idDestinataire);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Erreur lors de l'envoi de la notification via FCM");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'envoi de la notification à l'utilisateur {UserId}", idDestinataire);
                return false;
            }
        }

        /// <summary>
        /// Envoie une notification à plusieurs utilisateurs
        /// </summary>
        public async Task<int> SendNotificationToUsersAsync(
            List<int> idDestinataires,
            string titre,
            string contenu,
            string typeNotification,
            int? idExpediteur = null,
            Dictionary<string, string>? donnees = null,
            string? lienAction = null,
            string? icone = null)
        {
            int successCount = 0;
            var tasks = idDestinataires.Select(async idDestinataire =>
            {
                var success = await SendNotificationAsync(
                    idDestinataire,
                    titre,
                    contenu,
                    typeNotification,
                    idExpediteur,
                    donnees,
                    lienAction,
                    icone);
                
                if (success)
                    Interlocked.Increment(ref successCount);
            });

            await Task.WhenAll(tasks);
            return successCount;
        }

        /// <summary>
        /// Envoie une notification pour le lancement d'une séance
        /// </summary>
        public async Task<bool> NotifySeanceLanceeAsync(int idSeance, int? idExpediteur = null)
        {
            try
            {
                // Charger la séance avec ses relations
                var seance = await _context.Seances
                    .Include(s => s.Cours)
                    .FirstOrDefaultAsync(s => s.IdSeance == idSeance && s.Statut);

                if (seance == null || seance.Cours == null)
                {
                    _logger.LogWarning("Séance {SeanceId} non trouvée ou sans cours associé", idSeance);
                    return false;
                }

                // Récupérer tous les étudiants de la promotion via les cours-promotions
                var coursPromotions = await GetCoursPromotionsAsync(seance.IdCours.Value);
                var etudiants = new List<int>();

                foreach (var cp in coursPromotions)
                {
                    var etudiantsPromotion = await GetEtudiantsByPromotionAsync(cp.IdPromotion);
                    etudiants.AddRange(etudiantsPromotion);
                }

                if (!etudiants.Any())
                {
                    _logger.LogWarning("Aucun étudiant trouvé pour la séance {SeanceId}", seance.IdSeance);
                    return false;
                }

                var titre = $"📚 Séance de {seance.Cours.NomCours}";
                var contenu = $"La séance de {seance.Cours.NomCours} commence le {seance.DateSeance:dd/MM/yyyy} à {seance.HeureDebut:hh\\:mm}";
                
                var donnees = new Dictionary<string, string>
                {
                    { "type", "seance" },
                    { "idSeance", seance.IdSeance.ToString() },
                    { "idCours", seance.IdCours.ToString() },
                    { "action", "ouvrir_seance" }
                };

                var successCount = await SendNotificationToUsersAsync(
                    etudiants.Distinct().ToList(),
                    titre,
                    contenu,
                    "seance",
                    idExpediteur,
                    donnees,
                    $"/seances/{seance.IdSeance}",
                    "📚");

                _logger.LogInformation("Notification de séance envoyée à {Count} étudiants", successCount);
                return successCount > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'envoi de la notification de séance");
                return false;
            }
        }

        /// <summary>
        /// Envoie une notification pour un paiement de frais
        /// </summary>
        public async Task<bool> NotifyPaiementFraisAsync(int idPaiement, int? idExpediteur = null)
        {
            try
            {
                // Charger le paiement avec ses relations
                var paiement = await _context.Paiements
                    .Include(p => p.Etudiant)
                    .Include(p => p.Frais)
                    .FirstOrDefaultAsync(p => p.IdPaiement == idPaiement && p.Statut);

                if (paiement == null || !paiement.IdEtudiant.HasValue)
                {
                    _logger.LogWarning("Paiement {PaiementId} non trouvé ou sans étudiant associé", idPaiement);
                    return false;
                }

                // Récupérer l'utilisateur associé à l'étudiant
                var idUtilisateur = await GetUtilisateurIdByEtudiantIdAsync(paiement.IdEtudiant.Value);
                if (!idUtilisateur.HasValue)
                {
                    _logger.LogWarning("Aucun utilisateur trouvé pour l'étudiant {EtudiantId}", paiement.IdEtudiant);
                    return false;
                }

                var titre = paiement.StatutPaiement == "Confirmé" 
                    ? "✅ Paiement confirmé" 
                    : "💰 Nouveau paiement";
                
                var contenu = paiement.StatutPaiement == "Confirmé"
                    ? $"Votre paiement de {paiement.Montant} {paiement.Devise} a été confirmé avec succès."
                    : $"Un paiement de {paiement.Montant} {paiement.Devise} a été enregistré. Référence: {paiement.ReferencePaiement}";

                var donnees = new Dictionary<string, string>
                {
                    { "type", "paiement" },
                    { "idPaiement", paiement.IdPaiement.ToString() },
                    { "montant", paiement.Montant.ToString() },
                    { "devise", paiement.Devise ?? "USD" },
                    { "statut", paiement.StatutPaiement },
                    { "action", "ouvrir_paiements" }
                };

                var success = await SendNotificationAsync(
                    idUtilisateur.Value,
                    titre,
                    contenu,
                    "paiement",
                    idExpediteur,
                    donnees,
                    $"/paiements/{paiement.IdPaiement}",
                    paiement.StatutPaiement == "Confirmé" ? "✅" : "💰");

                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'envoi de la notification de paiement");
                return false;
            }
        }

        // Méthodes helper privées
        private async Task<List<CoursPromotion>> GetCoursPromotionsAsync(int idCours)
        {
            var coursPromotions = await _coursPromotionRepository.GetByCoursAsync(idCours);
            return coursPromotions.Where(cp => cp.Statut).ToList();
        }

        private async Task<List<int>> GetEtudiantsByPromotionAsync(int idPromotion)
        {
            var etudiants = await _etudiantRepository.GetByPromotionAsync(idPromotion);
            var utilisateurIds = new List<int>();

            foreach (var etudiant in etudiants)
            {
                // Récupérer l'utilisateur associé à l'étudiant
                var utilisateur = await _context.Utilisateurs
                    .FirstOrDefaultAsync(u => u.IdEtudiant == etudiant.IdEtudiant && u.Statut);
                if (utilisateur != null)
                {
                    utilisateurIds.Add(utilisateur.IdUtilisateur);
                }
            }

            return utilisateurIds;
        }

        private async Task<int?> GetUtilisateurIdByEtudiantIdAsync(int idEtudiant)
        {
            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.IdEtudiant == idEtudiant && u.Statut);
            return utilisateur?.IdUtilisateur;
        }
    }
}

