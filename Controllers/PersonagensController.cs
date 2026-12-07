using Microsoft.AspNetCore.Mvc;
using ProjetoDBZ.Models;
using ProjetoDBZ.Services;

namespace ProjetoDBZ.Controllers 
{
    [ApiController]
    [Route("api/[controller]")]

    public class PersonagensController : ControllerBase
    {
        private readonly IPersonagemService _personagemService;

        public PersonagensController(IPersonagemService personagemService)
        {
            _personagemService = personagemService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Personagem>>> GetPersonagens()
        {
            var personagens = await _personagemService.GetAllAsync();
            return Ok(personagens);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Personagem>> GetPersonagemById(int id)
        {
            var personagem = await _personagemService.GetByIdAsync(id);
            if (personagem == null)
            {
                return NotFound("Personagem não encontrado!");
            }
            return Ok(personagem);
        } 

        [HttpPost]
        public async Task<IActionResult> AddPersonagem(Personagem personagem){
            
            var addedPersonagem = await _personagemService.AddAsync(personagem);
            return Ok(addedPersonagem);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePersonagem(int id, Personagem personagem)
        {
            if (id != personagem.Id)
        {
            return BadRequest("O ID da rota não corresponde ao ID do personagem.");
        }

        var updated = await _personagemService.UpdateAsync(personagem);
        if (!updated)
        {
            return NotFound("Personagem não encontrado!");
        }

        return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePersonagem(int id)
        {
            var deleted = await _personagemService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound("Personagem não encontrado!");
            }
            return NoContent();
        }  
    }
}
    
