using akademiaAPI.Models;
using akademiaAPI.Models.Pagination;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using akademiaAPI.Data;

namespace akademiaAPI.Controllers
{
    // 🔐 PHASE 1 JWT: Controller protégé par défaut - Authentification requise
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EtudiantController : ControllerBase
    {
        private readonly IEtudiantRepository _etudiantRepository;
        private readonly akademiaDbContext _context;

        public EtudiantController(IEtudiantRepository etudiantRepository, akademiaDbContext context)
        {
            _etudiantRepository = etudiantRepository;
            _context = context;
        }

        // GET: api/Etudiant
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Etudiant>>> GetEtudiants()
        {
            var etudiants = await _etudiantRepository.GetAllAsync();
            return Ok(etudiants);
        }

        // GET: api/Etudiant/with-accounts
        [HttpGet("with-accounts")]
        public async Task<ActionResult<IEnumerable<object>>> GetEtudiantsWithAccounts()
        {
            var etudiants = await _etudiantRepository.GetAllAsync();
            var response = new List<object>();

            foreach (var etudiant in etudiants)
            {
                // Récupérer les informations du compte utilisateur pour chaque étudiant
                var utilisateur = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .Where(u => u.Email == etudiant.EmailEtudiant || 
                               (etudiant.Matricule != null && u.DefaultUsername.Contains(etudiant.Matricule.ToLower())))
                    .Where(u => u.Role.Nom == "Etudiant")
                    .OrderByDescending(u => u.DateCreation)
                    .FirstOrDefaultAsync();

                response.Add(new
                {
                    etudiant = etudiant,
                    compteUtilisateur = utilisateur != null ? new
                    {
                        IdUtilisateur = utilisateur.IdUtilisateur,
                        IdEtudiant = etudiant.IdEtudiant,
                        Email = utilisateur.Email,
                        DefaultUsername = utilisateur.DefaultUsername ?? "",
                        Telephone = utilisateur.Telephone ?? "",
                        NomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                        Role = "Etudiant"
                    } : null
                });
            }

            return Ok(response);
        }

        // 🚀 GET: api/Etudiant/paged?pageNumber=1&pageSize=20
        // Version paginée pour grandes listes
        [HttpGet("paged")]
        public async Task<ActionResult<PagedList<Etudiant>>> GetEtudiantsPaged([FromQuery] PaginationParameters parameters)
        {
            var pagedEtudiants = await _etudiantRepository.GetAllPagedAsync(parameters);

            // Ajouter les métadonnées de pagination dans les headers HTTP
            // (utile pour les clients qui veulent afficher "Page X sur Y")
            Response.Headers.Add("X-Total-Count", pagedEtudiants.TotalCount.ToString());
            Response.Headers.Add("X-Page-Number", pagedEtudiants.CurrentPage.ToString());
            Response.Headers.Add("X-Page-Size", pagedEtudiants.PageSize.ToString());
            Response.Headers.Add("X-Total-Pages", pagedEtudiants.TotalPages.ToString());
            Response.Headers.Add("X-Has-Previous", pagedEtudiants.HasPrevious.ToString());
            Response.Headers.Add("X-Has-Next", pagedEtudiants.HasNext.ToString());

            return Ok(pagedEtudiants);
        }

        // GET: api/Etudiant/universite/{id}
        [HttpGet("universite/{id}")]
        public async Task<ActionResult<IEnumerable<Etudiant>>> GetEtudiantsByUniversiteId(int id)
        {
            var etudiants = await _etudiantRepository.GetByUniversiteIdAsync(id);
            return Ok(etudiants);
        }

        // GET: api/Etudiant/universite/{id}/with-accounts
        [HttpGet("universite/{id}/with-accounts")]
        public async Task<ActionResult<IEnumerable<object>>> GetEtudiantsByUniversiteIdWithAccounts(int id)
        {
            var etudiants = await _etudiantRepository.GetByUniversiteIdAsync(id);
            var response = new List<object>();

            foreach (var etudiant in etudiants)
            {
                // Récupérer les informations du compte utilisateur pour chaque étudiant
                var utilisateur = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .Where(u => u.Email == etudiant.EmailEtudiant || 
                               (etudiant.Matricule != null && u.DefaultUsername.Contains(etudiant.Matricule.ToLower())))
                    .Where(u => u.Role.Nom == "Etudiant")
                    .OrderByDescending(u => u.DateCreation)
                    .FirstOrDefaultAsync();

                response.Add(new
                {
                    etudiant = etudiant,
                    compteUtilisateur = utilisateur != null ? new
                    {
                        IdUtilisateur = utilisateur.IdUtilisateur,
                        IdEtudiant = etudiant.IdEtudiant,
                        Email = utilisateur.Email,
                        DefaultUsername = utilisateur.DefaultUsername ?? "",
                        Telephone = utilisateur.Telephone ?? "",
                        NomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                        Role = "Etudiant"
                    } : null
                });
            }

            return Ok(response);
        }

        // GET: api/Etudiant/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetEtudiant(int id)
        {
            var etudiant = await _etudiantRepository.GetByIdAsync(id);
            if (etudiant == null)
            {
                return NotFound();
            }

            // ✨ NOUVEAU : Récupérer les informations du compte utilisateur associé
            var utilisateur = await _context.Utilisateurs
                .Include(u => u.Role)
                .Where(u => u.Email == etudiant.EmailEtudiant || 
                           (etudiant.Matricule != null && u.DefaultUsername.Contains(etudiant.Matricule.ToLower())))
                .Where(u => u.Role.Nom == "Etudiant")
                .OrderByDescending(u => u.DateCreation)
                .FirstOrDefaultAsync();

            var response = new
            {
                etudiant = etudiant,
                compteUtilisateur = utilisateur != null ? new
                {
                    IdUtilisateur = utilisateur.IdUtilisateur,
                    IdEtudiant = etudiant.IdEtudiant,
                    Email = utilisateur.Email,
                    DefaultUsername = utilisateur.DefaultUsername ?? "",
                    Telephone = utilisateur.Telephone ?? "",
                    NomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                    Role = "Etudiant"
                } : null
            };

            return Ok(response);
        }

        // GET: api/Etudiant/reference/Etudiant-20240814-ABC12345
        [HttpGet("reference/{reference}")]
        public async Task<ActionResult<Etudiant>> GetEtudiantByReference(Guid reference)
        {
            var etudiant = await _etudiantRepository.GetByReferenceAsync(reference);
            if (etudiant == null)
            {
                return NotFound();
            }
            return Ok(etudiant);
        }

        // GET: api/Etudiant/serialNumber/Etudiant-20240814
        [HttpGet("serialNumber/{serialNumber}")]
        public async Task<ActionResult<Etudiant>> GetBySerialNumber(string serialNumber)
        {
            var etudiant = await _etudiantRepository.GetBySerialNumberAsync(serialNumber);
            if (etudiant == null)
            {
                return NotFound();
            }
            return Ok(etudiant);
        }

        // GET: api/Etudiant/Promotion/5
        [HttpGet("Promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<Etudiant>>> GetEtudiantsByPromotion(int idPromotion)
        {
            var etudiants = await _etudiantRepository.GetByPromotionAsync(idPromotion);
            return Ok(etudiants);
        }

        // GET: api/Etudiant/Promotion/{idPromotion}/with-accounts
        [HttpGet("Promotion/{idPromotion}/with-accounts")]
        public async Task<ActionResult<IEnumerable<object>>> GetEtudiantsByPromotionWithAccounts(int idPromotion)
        {
            var etudiants = await _etudiantRepository.GetByPromotionAsync(idPromotion);
            var response = new List<object>();

            foreach (var etudiant in etudiants)
            {
                // Récupérer les informations du compte utilisateur pour chaque étudiant
                var utilisateur = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .Where(u => u.Email == etudiant.EmailEtudiant || 
                               (etudiant.Matricule != null && u.DefaultUsername.Contains(etudiant.Matricule.ToLower())))
                    .Where(u => u.Role.Nom == "Etudiant")
                    .OrderByDescending(u => u.DateCreation)
                    .FirstOrDefaultAsync();

                response.Add(new
                {
                    etudiant = etudiant,
                    compteUtilisateur = utilisateur != null ? new
                    {
                        IdUtilisateur = utilisateur.IdUtilisateur,
                        IdEtudiant = etudiant.IdEtudiant,
                        Email = utilisateur.Email,
                        DefaultUsername = utilisateur.DefaultUsername ?? "",
                        Telephone = utilisateur.Telephone ?? "",
                        NomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                        Role = "Etudiant"
                    } : null
                });
            }

            return Ok(response);
        }

        // GET: api/Etudiant/site/5
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<Etudiant>>> GetEtudiantsBySite(int idSite)
        {
            var etudiants = await _etudiantRepository.GetBySiteAsync(idSite);
            return Ok(etudiants);
        }

        // GET: api/Etudiant/site/{idSite}/with-accounts
        [HttpGet("site/{idSite}/with-accounts")]
        public async Task<ActionResult<IEnumerable<object>>> GetEtudiantsBySiteWithAccounts(int idSite)
        {
            var etudiants = await _etudiantRepository.GetBySiteAsync(idSite);
            var response = new List<object>();

            foreach (var etudiant in etudiants)
            {
                // Récupérer les informations du compte utilisateur pour chaque étudiant
                var utilisateur = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .Where(u => u.Email == etudiant.EmailEtudiant || 
                               (etudiant.Matricule != null && u.DefaultUsername.Contains(etudiant.Matricule.ToLower())))
                    .Where(u => u.Role.Nom == "Etudiant")
                    .OrderByDescending(u => u.DateCreation)
                    .FirstOrDefaultAsync();

                response.Add(new
                {
                    etudiant = etudiant,
                    compteUtilisateur = utilisateur != null ? new
                    {
                        IdUtilisateur = utilisateur.IdUtilisateur,
                        IdEtudiant = etudiant.IdEtudiant,
                        Email = utilisateur.Email,
                        DefaultUsername = utilisateur.DefaultUsername ?? "",
                        Telephone = utilisateur.Telephone ?? "",
                        NomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                        Role = "Etudiant"
                    } : null
                });
            }

            return Ok(response);
        }

        // GET: api/Etudiant/statut/true
        [HttpGet("statut/{statut}")]
        public async Task<ActionResult<IEnumerable<Etudiant>>> GetEtudiantsByStatut(bool statut)
        {
            var etudiants = await _etudiantRepository.GetByStatutAsync(statut);
            return Ok(etudiants);
        }

        // GET: api/Etudiant/5/notes
        [HttpGet("{id}/notes")]
        public async Task<ActionResult<IEnumerable<Note>>> GetNotesByEtudiant(int id)
        {
            var notes = await _etudiantRepository.GetNotesAsync(id);
            return Ok(notes);
        }

        // GET: api/Etudiant/5/inscriptions
        [HttpGet("{id}/inscriptions")]
        public async Task<ActionResult<IEnumerable<Inscription>>> GetInscriptionsByEtudiant(int id)
        {
            var inscriptions = await _etudiantRepository.GetInscriptionsAsync(id);
            return Ok(inscriptions);
        }

        // GET: api/Etudiant/5/paiements
        [HttpGet("{id}/paiements")]
        public async Task<ActionResult<IEnumerable<Paiement>>> GetPaiementsByEtudiant(int id)
        {
            var paiements = await _etudiantRepository.GetPaiementsAsync(id);
            return Ok(paiements);
        }

        // GET: api/Etudiant/5/presences
        //[HttpGet("{id}/presences")]
        //public async Task<ActionResult<IEnumerable<Presence>>> GetPresencesByEtudiant(int id)
        //{
        //    var presences = await _etudiantRepository.GetPresencesAsync(id);
        //    return Ok(presences);
        //}

        // GET: api/Etudiant/5/documents
        [HttpGet("{id}/documents")]
        public async Task<ActionResult<IEnumerable<Document>>> GetDocumentsByEtudiant(int id)
        {
            var documents = await _etudiantRepository.GetDocumentsAsync(id);
            return Ok(documents);
        }

        // GET: api/Etudiant/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> EtudiantExists(int id)
        {
            var exists = await _etudiantRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // GET: api/Etudiant/exists/reference/Etudiant-20240814-ABC12345
        [HttpGet("exists/reference/{reference}")]
        public async Task<ActionResult<bool>> EtudiantExistsByReference(Guid reference)
        {
            var exists = await _etudiantRepository.ExistsByReferenceAsync(reference);
            return Ok(exists);
        }

        //// POST: api/Etudiant
        //[HttpPost]
        //public async Task<ActionResult<Etudiant>> CreateEtudiant(Etudiant etudiant)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    // Vérifier si un élève avec la même référence existe déjà
        //    if (await _etudiantRepository.ExistsByReferenceAsync(etudiant.ReferenceEtudiant))
        //    {
        //        return BadRequest("Un élève avec cette référence existe déjà.");
        //    }

        //    var createdEtudiant = await _etudiantRepository.CreateAsync(etudiant);
        //    return CreatedAtAction(nameof(GetEtudiant), new { id = createdEtudiant.IdEtudiant }, createdEtudiant);
        //}

        // PUT: api/Etudiant/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEtudiant(int id, Etudiant etudiant)
        {
            if (id != etudiant.IdEtudiant)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingEtudiant = await _etudiantRepository.GetByIdAsync(id);
            if (existingEtudiant == null)
            {
                return NotFound();
            }

            var updatedEtudiant = await _etudiantRepository.UpdateAsync(etudiant);
            if (updatedEtudiant == null)
            {
                return NotFound();
            }

            return NoContent();
        }


        [HttpPut("serialNumber/{id}")]
        public async Task<IActionResult> UpdateSerialNumber(int id, string serialNumber)
        {

            var existingEtudiant = await _etudiantRepository.GetByIdAsync(id);
            if (existingEtudiant == null)
            {
                return NotFound();
            }

            var updatedEtudiant = await _etudiantRepository.UpdateSerialNumberAsync(id, serialNumber);
            if (updatedEtudiant == null)
            {
                return NotFound();
            }

            return NoContent();
        }


        // DELETE: api/Etudiant/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEtudiant(int id)
        {
            var etudiant = await _etudiantRepository.GetByIdAsync(id);
            if (etudiant == null)
            {
                return NotFound();
            }

            // Vérifier s'il y a des inscriptions associées
            var inscriptions = await _etudiantRepository.GetInscriptionsAsync(id);
            if (inscriptions.Any())
            {
                return BadRequest("Impossible de supprimer cet élève car il a des inscriptions associées.");
            }

            var success = await _etudiantRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Etudiant/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _etudiantRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Étudiant non trouvé" });
                }

                // Récupérer l'étudiant mis à jour
                var etudiantAvecRelations = await _etudiantRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    etudiant = etudiantAvecRelations,
                    nouveauStatut = etudiantAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
