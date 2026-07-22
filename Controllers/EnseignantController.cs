using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnseignantController : ControllerBase
    {
        private readonly IEnseignantRepository _enseignantRepository;
        private readonly akademiaDbContext _context;

        public EnseignantController(IEnseignantRepository enseignantRepository, akademiaDbContext context)
        {
            _enseignantRepository = enseignantRepository;
            _context = context;
        }

        // GET: api/Enseignant
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Enseignant>>> GetEnseignants()
        {
            var enseignants = await _enseignantRepository.GetAllAsync();
            return Ok(enseignants);
        }

        // GET: api/Enseignant/with-accounts
        [HttpGet("with-accounts")]
        public async Task<ActionResult<IEnumerable<object>>> GetEnseignantsWithAccounts()
        {
            var enseignants = await _enseignantRepository.GetAllAsync();
            var response = new List<object>();

            foreach (var enseignant in enseignants)
            {
                // Récupérer les informations du compte utilisateur pour chaque enseignant
                var utilisateur = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .Where(u => u.Email == enseignant.EmailEnseignant || 
                               (enseignant.Matricule != null && u.DefaultUsername.Contains(enseignant.Matricule.ToLower())))
                    .Where(u => u.Role.Nom == "Enseignant")
                    .OrderByDescending(u => u.DateCreation)
                    .FirstOrDefaultAsync();

                response.Add(new
                {
                    enseignant = enseignant,
                    compteUtilisateur = utilisateur != null ? new
                    {
                        idUtilisateur = utilisateur.IdUtilisateur,
                        idEnseignant = utilisateur.IdEnseignant,
                        email = utilisateur.Email,
                        telephone = utilisateur.Telephone,
                        DefaultUsername = utilisateur.DefaultUsername,
                        nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                        role = "Enseignant",
                        statutConnexion = utilisateur.Statut,
                        dateCreation = utilisateur.DateCreation,
                        doitChangerMotDePasse = utilisateur.DoitChangerMotDePasse
                    } : null
                });
            }

            return Ok(response);
        }

        // GET: api/Enseignant/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetEnseignant(int id)
        {
            var enseignant = await _enseignantRepository.GetByIdAsync(id);
            if (enseignant == null)
            {
                return NotFound();
            }

            // ✨ NOUVEAU : Récupérer les informations du compte utilisateur associé
            var utilisateur = await _context.Utilisateurs
                .Include(u => u.Role)
                .Where(u => u.Email == enseignant.EmailEnseignant || 
                           (enseignant.Matricule != null && u.DefaultUsername.Contains(enseignant.Matricule.ToLower())))
                .Where(u => u.Role.Nom == "Enseignant")
                .OrderByDescending(u => u.DateCreation)
                .FirstOrDefaultAsync();

            var response = new
            {
                enseignant = enseignant,
                compteUtilisateur = utilisateur != null ? new
                {
                    idUtilisateur = utilisateur.IdUtilisateur,
                    idEnseignant = utilisateur.IdEnseignant,
                    email = utilisateur.Email,
                    telephone = utilisateur.Telephone,
                    DefaultUsername = utilisateur.DefaultUsername,
                    nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                    role = "Enseignant",
                    statutConnexion = utilisateur.Statut,
                    dateCreation = utilisateur.DateCreation,
                    doitChangerMotDePasse = utilisateur.DoitChangerMotDePasse
                } : null
            };

            return Ok(response);
        }

        // GET: api/Enseignant/universite/5
        [HttpGet("universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<Enseignant>>> GetEnseignantsByUniversite(int idUniversite)
        {
            var enseignants = await _enseignantRepository.GetByUniversiteAsync(idUniversite);
            return Ok(enseignants);
        }

        // GET: api/Enseignant/universite/5/with-accounts
        [HttpGet("universite/{idUniversite}/with-accounts")]
        public async Task<ActionResult<IEnumerable<object>>> GetEnseignantsByUniversiteWithAccounts(int idUniversite)
        {
            var enseignants = await _enseignantRepository.GetByUniversiteAsync(idUniversite);
            var response = new List<object>();

            foreach (var enseignant in enseignants)
            {
                // Récupérer les informations du compte utilisateur pour chaque enseignant
                var utilisateur = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .Where(u => u.Email == enseignant.EmailEnseignant || 
                               (enseignant.Matricule != null && u.DefaultUsername.Contains(enseignant.Matricule.ToLower())))
                    .Where(u => u.Role.Nom == "Enseignant")
                    .OrderByDescending(u => u.DateCreation)
                    .FirstOrDefaultAsync();

                response.Add(new
                {
                    enseignant = enseignant,
                    compteUtilisateur = utilisateur != null ? new
                    {
                        idUtilisateur = utilisateur.IdUtilisateur,
                        idEnseignant = utilisateur.IdEnseignant,
                        email = utilisateur.Email,
                        telephone = utilisateur.Telephone,
                        DefaultUsername = utilisateur.DefaultUsername,
                        nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                        role = "Enseignant",
                        statutConnexion = utilisateur.Statut,
                        dateCreation = utilisateur.DateCreation,
                        doitChangerMotDePasse = utilisateur.DoitChangerMotDePasse
                    } : null
                });
            }

            return Ok(response);
        }

        // GET: api/Enseignant/specialite
        [HttpGet("specialite/{specialite}")]
        public async Task<ActionResult<IEnumerable<Enseignant>>> GetBySpecialite(string specialite)
        {
            var enseignants = await _enseignantRepository.GetBySpecialiteAsync(specialite);
            return Ok(enseignants);
        }

        // GET: api/Enseignant/typeEngagement
        [HttpGet("typeEngagement/{typeEngagement}")]
        public async Task<ActionResult<IEnumerable<Enseignant>>> GetByTypeEngagement(string typeEngagement)
        {
            var enseignants = await _enseignantRepository.GetByTypeEngagementAsync(typeEngagement);
            return Ok(enseignants);
        }

        // GET: api/Enseignant/matiere/5
        [HttpGet("matiere/{idMatiere}")]
        //public async Task<ActionResult<IEnumerable<Enseignant>>> GetEnseignantsByMatiere(int idMatiere)
        //{
        //    var enseignants = await _enseignantRepository.GetByMatiereAsync(idMatiere);
        //    return Ok(enseignants);
        //}

        // GET: api/Enseignant/statut/true
        [HttpGet("statut/{statut}")]
        public async Task<ActionResult<IEnumerable<Enseignant>>> GetEnseignantsByStatut(bool statut)
        {
            var enseignants = await _enseignantRepository.GetByStatutAsync(statut);
            return Ok(enseignants);
        }

        // GET: api/Enseignant/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> EnseignantExists(int id)
        {
            var exists = await _enseignantRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/Enseignant
        [HttpPost]
        public async Task<ActionResult<object>> CreateEnseignant(Enseignant enseignant)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // ✨ NOUVEAU : Générer le matricule SEULEMENT si l'enseignant ne l'a pas fourni
            if (string.IsNullOrWhiteSpace(enseignant.Matricule))
            {
                // Générer un matricule simple pour les enseignants : ENS + Année + Séquence
                enseignant.Matricule = await GenerateMatriculeEnseignantAsync(enseignant);
            }
            // Sinon, utiliser le matricule fourni (établissements existants)

            var createdEnseignant = await _enseignantRepository.CreateAsync(enseignant);
            
            // Récupérer les informations du compte utilisateur créé automatiquement
            // On cherche l'utilisateur Enseignant avec le même matricule dans l'email
            var utilisateurs = await _context.Utilisateurs
                .Include(u => u.Role)
                //.Where(u => u.Email.Contains(createdEnseignant.Matricule.ToLower()))
                .Where(u => u.Email == enseignant.EmailEnseignant || u.DefaultUsername.Contains(createdEnseignant.Matricule.ToLower()))
                .Where(u => u.Role.Nom == "Enseignant")
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();
            
            var utilisateur = utilisateurs.FirstOrDefault();
            
            var response = new
            {
                enseignant = createdEnseignant,
                compteUtilisateur = utilisateur != null ? new
                {
                    idUtilisateur = utilisateur.IdUtilisateur,
                    idEnseignant = utilisateur.IdEnseignant,
                    email = utilisateur.Email,
                    telephone = utilisateur.Telephone,
                    DefaultUsername = utilisateur.DefaultUsername,
                    motDePasseParDefaut = "123456", // Mot de passe par défaut
                    nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                    role = "Enseignant"
                } : null
            };
            
            return CreatedAtAction(nameof(GetEnseignant), new { id = createdEnseignant.IdEnseignant }, response);
        }

        // POST: api/Enseignant/bulk
        [HttpPost("bulk")]
        public async Task<ActionResult<object>> CreateEnseignantsBulk([FromBody] List<Enseignant> enseignants)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (enseignants == null || !enseignants.Any())
            {
                return BadRequest("La liste des enseignants ne peut pas être vide.");
            }

            if (enseignants.Count > 100) // Limite de sécurité
            {
                return BadRequest("Vous ne pouvez pas insérer plus de 100 enseignants en une seule fois.");
            }

            var results = new List<object>();
            var errors = new List<string>();
            var successCount = 0;
            var errorCount = 0;

            foreach (var enseignant in enseignants)
            {
                try
                {
                    // ✨ Générer le matricule SEULEMENT si l'enseignant ne l'a pas fourni
                    if (string.IsNullOrWhiteSpace(enseignant.Matricule))
                    {
                        enseignant.Matricule = await GenerateMatriculeEnseignantAsync(enseignant);
                    }

                    var createdEnseignant = await _enseignantRepository.CreateAsync(enseignant);
                    
                    // Récupérer les informations du compte utilisateur créé automatiquement
                    var utilisateur = await _context.Utilisateurs
                        .Include(u => u.Role)
                        .Where(u => u.Email == enseignant.EmailEnseignant || 
                                   (createdEnseignant.Matricule != null && u.DefaultUsername.Contains(createdEnseignant.Matricule.ToLower())))
                        .Where(u => u.Role.Nom == "Enseignant")
                        .OrderByDescending(u => u.DateCreation)
                        .FirstOrDefaultAsync();

                    results.Add(new
                    {
                        success = true,
                        enseignant = createdEnseignant,
                        compteUtilisateur = utilisateur != null ? new
                        {
                            idUtilisateur = utilisateur.IdUtilisateur,
                            idEnseignant = utilisateur.IdEnseignant,
                            email = utilisateur.Email,
                            telephone = utilisateur.Telephone,
                            DefaultUsername = utilisateur.DefaultUsername,
                            motDePasseParDefaut = "123456",
                            nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                            role = "Enseignant"
                        } : null,
                        message = $"Enseignant '{enseignant.Nom} {enseignant.Prenom}' créé avec succès"
                    });
                    successCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Erreur lors de la création de l'enseignant '{enseignant.Nom} {enseignant.Prenom}': {ex.Message}");
                    errorCount++;
                }
            }

            return Ok(new
            {
                total = enseignants.Count,
                successCount = successCount,
                errorCount = errorCount,
                results = results,
                errors = errors,
                message = $"Traitement terminé: {successCount} succès, {errorCount} erreurs sur {enseignants.Count} enseignants"
            });
        }

        // PUT: api/Enseignant/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEnseignant(int id, Enseignant enseignant)
        {
            if (id != enseignant.IdEnseignant)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedEnseignant = await _enseignantRepository.UpdateAsync(enseignant);
            if (updatedEnseignant == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Enseignant/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnseignant(int id)
        {
            var success = await _enseignantRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Enseignant/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _enseignantRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Enseignant non trouvé" });
                }

                // Récupérer l'enseignant mis à jour
                var enseignantAvecRelations = await _enseignantRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    enseignant = enseignantAvecRelations,
                    nouveauStatut = enseignantAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }

        /// <summary>
        /// Génère un matricule unique pour un enseignant
        /// Format: ENS{Initiales}{Année}{Séquence}
        /// Exemple: ENSJK25001
        /// </summary>
        private async Task<string> GenerateMatriculeEnseignantAsync(Enseignant enseignant)
        {
            // A. Préfixe "ENS" pour Enseignant
            string matricule = "ENS";

            // B. Initiales du nom et prénom (2 caractères)
            matricule += !string.IsNullOrWhiteSpace(enseignant.Nom)
                ? char.ToUpper(enseignant.Nom[0])
                : 'X';
            matricule += !string.IsNullOrWhiteSpace(enseignant.Prenom)
                ? char.ToUpper(enseignant.Prenom[0])
                : 'X';

            // C. Deux derniers chiffres de l'année en cours
            matricule += DateTime.Now.Year.ToString().Substring(2);

            // D. Trouver la dernière séquence pour ce préfixe
            var lastMatricule = await _context.Enseignants
                .Where(e => e.Matricule.StartsWith(matricule))
                .OrderByDescending(e => e.Matricule)
                .Select(e => e.Matricule)
                .FirstOrDefaultAsync();

            int sequence = 1;
            if (lastMatricule != null && lastMatricule.Length > matricule.Length)
            {
                // Extraire le numéro de séquence et incrémenter
                var sequenceStr = lastMatricule.Substring(matricule.Length);
                if (int.TryParse(sequenceStr, out int lastSeq))
                {
                    sequence = lastSeq + 1;
                }
            }

            // E. Ajouter la séquence à 3 chiffres pour garantir l'unicité
            matricule += sequence.ToString("D3");

            return matricule;
        }
    }
}
