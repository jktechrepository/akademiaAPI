using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentRepository _documentRepository;

        public DocumentController(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        // GET: api/Document
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Document>>> GetDocuments()
        {
            var documents = await _documentRepository.GetAllAsync();
            return Ok(documents);
        }

        // GET: api/Document/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Document>> GetDocument(int id)
        {
            var document = await _documentRepository.GetByIdAsync(id);
            if (document == null)
            {
                return NotFound();
            }
            return Ok(document);
        }

        // GET: api/Document/Etudiant/5
        [HttpGet("Etudiant/{idEtudiant}")]
        public async Task<ActionResult<IEnumerable<Document>>> GetDocumentsByEtudiant(int idEtudiant)
        {
            var documents = await _documentRepository.GetByEtudiantAsync(idEtudiant);
            return Ok(documents);
        }

        // GET: api/Document/enseignant/5
        [HttpGet("enseignant/{idEnseignant}")]
        //public async Task<ActionResult<IEnumerable<Document>>> GetDocumentsByEnseignant(int idEnseignant)
        //{
        //    var documents = await _documentRepository.GetByEnseignantAsync(idEnseignant);
        //    return Ok(documents);
        //}

        // GET: api/Document/type/Bulletin
        [HttpGet("type/{type}")]
        //public async Task<ActionResult<IEnumerable<Document>>> GetDocumentsByType(string type)
        //{
        //    var documents = await _documentRepository.GetByTypeAsync(type);
        //    return Ok(documents);
        //}

        // GET: api/Document/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<Document>>> GetDocumentsByStatut(bool statut)
        //{
        //    var documents = await _documentRepository.GetByStatutAsync(statut);
        //    return Ok(documents);
        //}

        // GET: api/Document/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> DocumentExists(int id)
        {
            var exists = await _documentRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/Document
        [HttpPost]
        public async Task<ActionResult<Document>> CreateDocument(Document document)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdDocument = await _documentRepository.CreateAsync(document);
            return CreatedAtAction(nameof(GetDocument), new { id = createdDocument.IdDocument }, createdDocument);
        }

        // PUT: api/Document/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocument(int id, Document document)
        {
            if (id != document.IdDocument)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedDocument = await _documentRepository.UpdateAsync(document);
            if (updatedDocument == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Document/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var success = await _documentRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Document/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _documentRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Document non trouvé" });
                }

                // Récupérer le document mis à jour
                var documentAvecRelations = await _documentRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    document = documentAvecRelations,
                    nouveauStatut = documentAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
