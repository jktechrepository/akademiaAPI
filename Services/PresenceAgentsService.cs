using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service pour la gestion du pointage de présence du personnel (Enseignants et Agents)
    /// </summary>
    public class PresenceAgentsService : IPresenceAgentsRepository
    {
        private readonly akademiaDbContext _context;
        private readonly ILogger<PresenceAgentsService> _logger;

        public PresenceAgentsService(akademiaDbContext context, ILogger<PresenceAgentsService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region CRUD DE BASE

        public async Task<IEnumerable<PresenceAgents>> GetAllAsync()
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.Statut == true)
                .OrderByDescending(p => p.DatePresence)
                .ThenByDescending(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<PresenceAgents> GetByIdAsync(int id)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Include(p => p.Validateur)
                .Where(p => p.Statut == true)
                .FirstOrDefaultAsync(p => p.IdPresenceAgents == id);
        }

        public async Task<PresenceAgents> CreateAsync(PresenceAgents presence)
        {
            presence.DateCreation = DateTime.Now;
            presence.Statut = true;

            // Validation ModePointage
            if (!string.IsNullOrWhiteSpace(presence.ModePointage))
            {
                var allowedModes = new[] { "Badge", "Biométrique", "Manuel", "QRCode", "Mobile", "Web" };
                if (!allowedModes.Contains(presence.ModePointage, StringComparer.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("ModePointage invalide. Valeurs autorisées: Badge, Biométrique, Manuel, QRCode, Mobile, Web");
                }
                // Normaliser le casing
                presence.ModePointage = allowedModes.First(m => m.Equals(presence.ModePointage, StringComparison.OrdinalIgnoreCase));
            }

            _context.PresenceAgents.Add(presence);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"✅ Présence créée: Type={presence.TypePersonnel}, Date={presence.DatePresence:yyyy-MM-dd}");

            return presence;
        }

        public async Task<PresenceAgents> UpdateAsync(PresenceAgents presence)
        {
            presence.DateModification = DateTime.Now;

            _context.Entry(presence).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            _logger.LogInformation($"✏️ Présence mise à jour: ID={presence.IdPresenceAgents}");

            return presence;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var presence = await _context.PresenceAgents.FindAsync(id);
            if (presence == null)
                return false;

            // Soft delete
            presence.Statut = false;
            presence.DateModification = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation($"🗑️ Présence supprimée: ID={id}");

            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.PresenceAgents.AnyAsync(p => p.IdPresenceAgents == id && p.Statut == true);
        }

        #endregion

        #region POINTAGE

        public async Task<PresenceAgents> PointerArriveeAsync(
            int? idEnseignant, 
            int? idAgent, 
            string typePersonnel,
            DateTime datePresence, 
            TimeSpan heureArrivee, 
            string modePointage, 
            int? idSite = null,
            string? longitude = null, 
            string? latitude = null)
        {
            // Vérifier qu'on a bien un ID
            if (idEnseignant == null && idAgent == null)
            {
                throw new ArgumentException("Vous devez fournir soit un IdEnseignant soit un IdAgent");
            }

            // Valider ModePointage
            var allowedModes = new[] { "Badge", "Biométrique", "Manuel", "QRCode", "Mobile", "Web" };
            if (!allowedModes.Contains(modePointage, StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException("ModePointage invalide. Valeurs autorisées: Badge, Biométrique, Manuel, QRCode, Mobile, Web");
            }
            var normalizedMode = allowedModes.First(m => m.Equals(modePointage, StringComparison.OrdinalIgnoreCase));

            // Vérifier si déjà pointé aujourd'hui
            var idPersonnel = idEnseignant ?? idAgent;
            var dejaPointe = await HasPointeAujourdhui(idPersonnel.Value, typePersonnel);

            if (dejaPointe)
            {
                throw new InvalidOperationException($"Le personnel a déjà pointé aujourd'hui ({datePresence:yyyy-MM-dd})");
            }

            // Créer le pointage
            var presence = new PresenceAgents
            {
                IdEnseignant = idEnseignant,
                IdAgent = idAgent,
                TypePersonnel = typePersonnel,
                DatePresence = datePresence.Date, // Uniquement la date, pas l'heure
                HeureArrivee = heureArrivee,
                StatutPresence = "Present",
                ModePointage = normalizedMode,
                Longitude = longitude,
                Latitude = latitude,
                IdSite = idSite,
                EstValide = true,
                DateCreation = DateTime.Now,
                Statut = true
            };

            _context.PresenceAgents.Add(presence);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                $"👆 Pointage arrivée: {typePersonnel} (ID: {idPersonnel}), " +
                $"Date: {datePresence:yyyy-MM-dd}, Heure: {heureArrivee}");

            return presence;
        }

        public async Task<PresenceAgents> PointerDepartAsync(int idPresence, TimeSpan heureDepart)
        {
            var presence = await _context.PresenceAgents.FindAsync(idPresence);

            if (presence == null)
            {
                throw new KeyNotFoundException($"Présence avec ID {idPresence} introuvable");
            }

            if (presence.HeureDepart.HasValue)
            {
                throw new InvalidOperationException("Le départ a déjà été pointé");
            }

            // Mettre à jour l'heure de départ
            presence.HeureDepart = heureDepart;

            // Calculer les minutes travaillées en gérant le cas minuit (shift)
            int minutes;
            if (heureDepart >= presence.HeureArrivee)
            {
                minutes = (int)(heureDepart - presence.HeureArrivee).TotalMinutes;
            }
            else
            {
                // Départ après minuit: ajouter 24h
                minutes = (int)((TimeSpan.FromDays(1) - presence.HeureArrivee + heureDepart).TotalMinutes);
            }
            if (minutes < 0)
            {
                throw new InvalidOperationException("Heure de départ invalide par rapport à l'heure d'arrivée");
            }
            presence.MinutesTravaillees = minutes;

            presence.DateModification = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                $"👇 Pointage départ: ID={idPresence}, Heure={heureDepart}, " +
                $"Durée={presence.MinutesTravaillees} min");

            return presence;
        }

        public async Task<PresenceAgents> PointerBadgeAsync(
            string numeroBadge, 
            DateTime datePresence,
            TimeSpan heure, 
            string typePointage, 
            int? idSite = null)
        {
            // Rechercher le personnel par le numéro de badge (dans le matricule)
            var enseignant = await _context.Enseignants
                .FirstOrDefaultAsync(e => e.Matricule == numeroBadge && e.Statut == true);

            var agent = await _context.Agents
                .FirstOrDefaultAsync(a => a.Matricule == numeroBadge && a.Statut == true);

            if (enseignant == null && agent == null)
            {
                throw new KeyNotFoundException($"Aucun personnel trouvé avec le badge: {numeroBadge}");
            }

            var typePersonnel = enseignant != null ? "Enseignant" : "Agent";
            var idPersonnel = enseignant?.IdEnseignant ?? agent.IdAgent;

            // Si c'est une arrivée
            if (typePointage == "Arrivee")
            {
                return await PointerArriveeAsync(
                    enseignant?.IdEnseignant,
                    agent?.IdAgent,
                    typePersonnel,
                    datePresence,
                    heure,
                    "Badge",
                    idSite);
            }
            // Si c'est un départ
            else if (typePointage == "Depart")
            {
                var presenceDuJour = await GetPresenceDuJourAsync(idPersonnel, typePersonnel, datePresence);

                if (presenceDuJour == null)
                {
                    throw new InvalidOperationException("Aucun pointage d'arrivée trouvé pour aujourd'hui");
                }

                return await PointerDepartAsync(presenceDuJour.IdPresenceAgents, heure);
            }
            else
            {
                throw new ArgumentException("TypePointage doit être 'Arrivee' ou 'Depart'");
            }
        }

        #endregion

        #region RECHERCHES PAR PERSONNEL

        public async Task<IEnumerable<PresenceAgents>> GetByEnseignantAsync(int idEnseignant)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Site)
                .Where(p => p.IdEnseignant == idEnseignant && p.Statut == true)
                .OrderByDescending(p => p.DatePresence)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetByAgentAsync(int idAgent)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.IdAgent == idAgent && p.Statut == true)
                .OrderByDescending(p => p.DatePresence)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetByPersonnelAsync(int idPersonnel, string typePersonnel)
        {
            if (typePersonnel == "Enseignant")
            {
                return await GetByEnseignantAsync(idPersonnel);
            }
            else if (typePersonnel == "Agent")
            {
                return await GetByAgentAsync(idPersonnel);
            }
            else
            {
                throw new ArgumentException("TypePersonnel doit être 'Enseignant' ou 'Agent'");
            }
        }

        #endregion

        #region RECHERCHES PAR DATE

        public async Task<IEnumerable<PresenceAgents>> GetByDateAsync(DateTime date)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Date == date.Date && p.Statut == true)
                .OrderBy(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Date >= dateDebut.Date && 
                           p.DatePresence.Date <= dateFin.Date && 
                           p.Statut == true)
                .OrderByDescending(p => p.DatePresence)
                .ThenBy(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetByMonthAsync(int mois, int annee)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Month == mois && 
                           p.DatePresence.Year == annee && 
                           p.Statut == true)
                .OrderBy(p => p.DatePresence)
                .ThenBy(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetByYearAsync(int annee)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Year == annee && p.Statut == true)
                .OrderBy(p => p.DatePresence)
                .ToListAsync();
        }

        #endregion

        #region RECHERCHES PAR SITE

        public async Task<IEnumerable<PresenceAgents>> GetBySiteAsync(int idSite)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.IdSite == idSite && p.Statut == true)
                .OrderByDescending(p => p.DatePresence)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetBySiteAndDateAsync(int idSite, DateTime date)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.IdSite == idSite && 
                           p.DatePresence.Date == date.Date && 
                           p.Statut == true)
                .OrderBy(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetBySiteAndDateRangeAsync(int idSite, DateTime dateDebut, DateTime dateFin)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.IdSite == idSite &&
                           p.DatePresence.Date >= dateDebut.Date &&
                           p.DatePresence.Date <= dateFin.Date &&
                           p.Statut == true)
                .OrderByDescending(p => p.DatePresence)
                .ToListAsync();
        }

        #endregion

        #region RECHERCHES PAR STATUT

        public async Task<IEnumerable<PresenceAgents>> GetByStatutAsync(string statutPresence)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.StatutPresence == statutPresence && p.Statut == true)
                .OrderByDescending(p => p.DatePresence)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetPresentsAsync(DateTime date, int? idSite = null)
        {
            var query = _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Date == date.Date && 
                           p.StatutPresence == "Present" && 
                           p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            return await query.OrderBy(p => p.HeureArrivee).ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetAbsentsAsync(DateTime date, int? idSite = null)
        {
            var query = _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Date == date.Date && 
                           p.StatutPresence == "Absent" && 
                           p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetRetardsAsync(DateTime date, int? idSite = null)
        {
            var query = _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Date == date.Date && 
                           p.StatutPresence == "Retard" && 
                           p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            return await query.OrderBy(p => p.HeureArrivee).ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetCongesAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Date >= dateDebut.Date &&
                           p.DatePresence.Date <= dateFin.Date &&
                           p.StatutPresence == "Congé" &&
                           p.Statut == true)
                .OrderBy(p => p.DatePresence)
                .ToListAsync();
        }

        #endregion

        #region VALIDATION

        public async Task<PresenceAgents> ValiderPresenceAsync(int idPresence, int idValidateur, string? commentaire = null)
        {
            var presence = await _context.PresenceAgents.FindAsync(idPresence);

            if (presence == null)
            {
                throw new KeyNotFoundException($"Présence avec ID {idPresence} introuvable");
            }

            presence.EstValide = true;
            presence.IdValidateur = idValidateur;
            presence.DateValidation = DateTime.Now;
            presence.CommentaireValidateur = commentaire;
            presence.DateModification = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation($"✅ Présence validée: ID={idPresence}, Validateur={idValidateur}");

            return presence;
        }

        public async Task<PresenceAgents> RejeterPresenceAsync(int idPresence, int idValidateur, string motif)
        {
            var presence = await _context.PresenceAgents.FindAsync(idPresence);

            if (presence == null)
            {
                throw new KeyNotFoundException($"Présence avec ID {idPresence} introuvable");
            }

            presence.EstValide = false;
            presence.IdValidateur = idValidateur;
            presence.DateValidation = DateTime.Now;
            presence.CommentaireValidateur = motif;
            presence.DateModification = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation($"❌ Présence rejetée: ID={idPresence}, Validateur={idValidateur}");

            return presence;
        }

        public async Task<IEnumerable<PresenceAgents>> GetPresencesNonValideesAsync()
        {
            return await _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.EstValide == false && p.Statut == true)
                .OrderByDescending(p => p.DatePresence)
                .ToListAsync();
        }

        #endregion

        #region JUSTIFICATION

        public async Task<PresenceAgents> JustifierAbsenceAsync(int idPresence, string motif, string? urlDocument = null)
        {
            var presence = await _context.PresenceAgents.FindAsync(idPresence);

            if (presence == null)
            {
                throw new KeyNotFoundException($"Présence avec ID {idPresence} introuvable");
            }

            presence.EstJustifie = true;
            presence.Motif = motif;
            presence.DocumentJustificatifUrl = urlDocument;
            presence.DateModification = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation($"📄 Absence justifiée: ID={idPresence}");

            return presence;
        }

        public async Task<IEnumerable<PresenceAgents>> GetAbsencesNonJustifieesAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.PresenceAgents
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Date >= dateDebut.Date &&
                           p.DatePresence.Date <= dateFin.Date &&
                           (p.StatutPresence == "Absent" || p.StatutPresence == "Retard") &&
                           p.EstJustifie == false &&
                           p.Statut == true)
                .OrderByDescending(p => p.DatePresence)
                .ToListAsync();
        }

        #endregion

        #region VÉRIFICATIONS

        public async Task<bool> HasPointeAujourdhui(int idPersonnel, string typePersonnel)
        {
            var aujourdHui = DateTime.Today;

            if (typePersonnel == "Enseignant")
            {
                return await _context.PresenceAgents
                    .AnyAsync(p => p.IdEnseignant == idPersonnel &&
                                  p.DatePresence.Date == aujourdHui &&
                                  p.Statut == true);
            }
            else if (typePersonnel == "Agent")
            {
                return await _context.PresenceAgents
                    .AnyAsync(p => p.IdAgent == idPersonnel &&
                                  p.DatePresence.Date == aujourdHui &&
                                  p.Statut == true);
            }

            return false;
        }

        public async Task<PresenceAgents?> GetPresenceDuJourAsync(int idPersonnel, string typePersonnel, DateTime date)
        {
            if (typePersonnel == "Enseignant")
            {
                return await _context.PresenceAgents
                    .FirstOrDefaultAsync(p => p.IdEnseignant == idPersonnel &&
                                             p.DatePresence.Date == date.Date &&
                                             p.Statut == true);
            }
            else if (typePersonnel == "Agent")
            {
                return await _context.PresenceAgents
                    .FirstOrDefaultAsync(p => p.IdAgent == idPersonnel &&
                                             p.DatePresence.Date == date.Date &&
                                             p.Statut == true);
            }

            return null;
        }

        public async Task<bool> CanPointerAsync(int idPersonnel, string typePersonnel, DateTime date)
        {
            var presenceDuJour = await GetPresenceDuJourAsync(idPersonnel, typePersonnel, date);
            return presenceDuJour == null;
        }

        #endregion

        #region STATISTIQUES

        public async Task<int> CountPresentsAsync(DateTime date, int? idSite = null)
        {
            var query = _context.PresenceAgents
                .Where(p => p.DatePresence.Date == date.Date &&
                           p.StatutPresence == "Present" &&
                           p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            return await query.CountAsync();
        }

        public async Task<int> CountAbsentsAsync(DateTime date, int? idSite = null)
        {
            var query = _context.PresenceAgents
                .Where(p => p.DatePresence.Date == date.Date &&
                           p.StatutPresence == "Absent" &&
                           p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            return await query.CountAsync();
        }

        public async Task<int> CountRetardsAsync(DateTime date, int? idSite = null)
        {
            var query = _context.PresenceAgents
                .Where(p => p.DatePresence.Date == date.Date &&
                           p.StatutPresence == "Retard" &&
                           p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            return await query.CountAsync();
        }

        public async Task<Dictionary<string, int>> GetStatistiquesJourAsync(DateTime date, int? idSite = null)
        {
            var query = _context.PresenceAgents
                .Where(p => p.DatePresence.Date == date.Date && p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            var stats = await query
                .GroupBy(p => p.StatutPresence)
                .Select(g => new { Statut = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Statut, x => x.Count);

            return stats;
        }

        public async Task<Dictionary<string, int>> GetStatistiquesMoisAsync(int mois, int annee, int? idSite = null)
        {
            var query = _context.PresenceAgents
                .Where(p => p.DatePresence.Month == mois &&
                           p.DatePresence.Year == annee &&
                           p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            var stats = await query
                .GroupBy(p => p.StatutPresence)
                .Select(g => new { Statut = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Statut, x => x.Count);

            return stats;
        }

        public async Task<Dictionary<string, object>> GetStatistiquesPersonnelAsync(
            int idPersonnel, 
            string typePersonnel,
            DateTime dateDebut, 
            DateTime dateFin)
        {
            IQueryable<PresenceAgents> query;

            if (typePersonnel == "Enseignant")
            {
                query = _context.PresenceAgents
                    .Where(p => p.IdEnseignant == idPersonnel);
            }
            else if (typePersonnel == "Agent")
            {
                query = _context.PresenceAgents
                    .Where(p => p.IdAgent == idPersonnel);
            }
            else
            {
                throw new ArgumentException("TypePersonnel doit être 'Enseignant' ou 'Agent'");
            }

            query = query.Where(p => p.DatePresence.Date >= dateDebut.Date &&
                                    p.DatePresence.Date <= dateFin.Date &&
                                    p.Statut == true);

            var presences = await query.ToListAsync();

            var stats = new Dictionary<string, object>
            {
                ["TotalJours"] = presences.Count,
                ["Presents"] = presences.Count(p => p.StatutPresence == "Present"),
                ["Absents"] = presences.Count(p => p.StatutPresence == "Absent"),
                ["Retards"] = presences.Count(p => p.StatutPresence == "Retard"),
                ["Conges"] = presences.Count(p => p.StatutPresence == "Congé"),
                ["TauxPresence"] = presences.Count > 0 
                    ? Math.Round((double)presences.Count(p => p.StatutPresence == "Present") / presences.Count * 100, 2)
                    : 0,
                ["HeuresMoyennesTravaillees"] = presences.Where(p => p.MinutesTravaillees.HasValue)
                    .Average(p => p.MinutesTravaillees) / 60.0
            };

            return stats;
        }

        #endregion

        #region RAPPORTS

        public async Task<IEnumerable<PresenceAgents>> GetRapportMensuelAsync(
            int idPersonnel, 
            string typePersonnel, 
            int mois, 
            int annee)
        {
            if (typePersonnel == "Enseignant")
            {
                return await _context.PresenceAgents
                    .AsNoTracking()
                    .Include(p => p.Enseignant)
                    .Include(p => p.Site)
                    .Where(p => p.IdEnseignant == idPersonnel &&
                               p.DatePresence.Month == mois &&
                               p.DatePresence.Year == annee &&
                               p.Statut == true)
                    .OrderBy(p => p.DatePresence)
                    .ToListAsync();
            }
            else if (typePersonnel == "Agent")
            {
                return await _context.PresenceAgents
                    .AsNoTracking()
                    .Include(p => p.Agent)
                    .Include(p => p.Site)
                    .Where(p => p.IdAgent == idPersonnel &&
                               p.DatePresence.Month == mois &&
                               p.DatePresence.Year == annee &&
                               p.Statut == true)
                    .OrderBy(p => p.DatePresence)
                    .ToListAsync();
            }

            return new List<PresenceAgents>();
        }

        public async Task<IEnumerable<PresenceAgents>> GetRapportRetardsAsync(
            DateTime dateDebut, 
            DateTime dateFin, 
            int? idSite = null)
        {
            var query = _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Date >= dateDebut.Date &&
                           p.DatePresence.Date <= dateFin.Date &&
                           p.StatutPresence == "Retard" &&
                           p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            return await query
                .OrderByDescending(p => p.DatePresence)
                .ThenBy(p => p.HeureArrivee)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceAgents>> GetRapportAbsencesAsync(
            DateTime dateDebut, 
            DateTime dateFin, 
            int? idSite = null)
        {
            var query = _context.PresenceAgents
                .AsNoTracking()
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.DatePresence.Date >= dateDebut.Date &&
                           p.DatePresence.Date <= dateFin.Date &&
                           p.StatutPresence == "Absent" &&
                           p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            return await query
                .OrderByDescending(p => p.DatePresence)
                .ToListAsync();
        }

        public async Task<List<object>> GetRapportAssiduiteAsync(
            DateTime dateDebut, 
            DateTime dateFin, 
            int? idSite = null)
        {
            // Rapport d'assiduité pour tous les personnels
            var query = _context.PresenceAgents
                .Where(p => p.DatePresence.Date >= dateDebut.Date &&
                           p.DatePresence.Date <= dateFin.Date &&
                           p.Statut == true);

            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            var presences = await query.ToListAsync();

            // Grouper par personnel
            var rapport = presences
                .GroupBy(p => new { p.TypePersonnel, IdPersonnel = p.IdEnseignant ?? p.IdAgent })
                .Select(g => new
                {
                    TypePersonnel = g.Key.TypePersonnel,
                    IdPersonnel = g.Key.IdPersonnel,
                    TotalJours = g.Count(),
                    Presents = g.Count(p => p.StatutPresence == "Present"),
                    Absents = g.Count(p => p.StatutPresence == "Absent"),
                    Retards = g.Count(p => p.StatutPresence == "Retard"),
                    TauxPresence = Math.Round((double)g.Count(p => p.StatutPresence == "Present") / g.Count() * 100, 2)
                })
                .OrderByDescending(x => x.TauxPresence)
                .Cast<object>()
                .ToList();

            return rapport;
        }

        #endregion

        #region RECHERCHE AVANCÉE

        public async Task<IEnumerable<PresenceAgents>> SearchAsync(
            string searchTerm, 
            DateTime? dateDebut = null,
            DateTime? dateFin = null, 
            int? idSite = null)
        {
            var query = _context.PresenceAgents
                .Include(p => p.Enseignant)
                .Include(p => p.Agent)
                .Include(p => p.Site)
                .Where(p => p.Statut == true);

            // Filtre par dates
            if (dateDebut.HasValue)
            {
                query = query.Where(p => p.DatePresence.Date >= dateDebut.Value.Date);
            }

            if (dateFin.HasValue)
            {
                query = query.Where(p => p.DatePresence.Date <= dateFin.Value.Date);
            }

            // Filtre par site
            if (idSite.HasValue)
            {
                query = query.Where(p => p.IdSite == idSite.Value);
            }

            // Recherche textuelle
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p =>
                    (p.Enseignant != null && (
                        p.Enseignant.Nom.Contains(searchTerm) ||
                        p.Enseignant.Prenom.Contains(searchTerm) ||
                        p.Enseignant.Matricule.Contains(searchTerm))) ||
                    (p.Agent != null && (
                        p.Agent.Nom.Contains(searchTerm) ||
                        p.Agent.Prenom.Contains(searchTerm) ||
                        p.Agent.Matricule.Contains(searchTerm))) ||
                    p.StatutPresence.Contains(searchTerm) ||
                    (p.Motif != null && p.Motif.Contains(searchTerm))
                );
            }

            return await query
                .OrderByDescending(p => p.DatePresence)
                .ThenBy(p => p.HeureArrivee)
                .ToListAsync();
        }

        #endregion
    }
}

