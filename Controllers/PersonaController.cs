using Microsoft.AspNetCore.Mvc;
using Entitidades;
using Repositorios;
using Models;
using Microsoft.EntityFrameworkCore;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonaController : ControllerBase
    {
        private readonly IPersonaRepositorio _personaRepositorio;

        public PersonaController(IPersonaRepositorio personaRepositorio)
        {
            _personaRepositorio = personaRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonaDTO>>> GetPersonas()
        {
            var personas = await _personaRepositorio.ObtPersonasAsinc();
            return Ok(personas.Select(p => ToDTO(p)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PersonaDTO>> GetPersonaPorId(int id)
        {
            var persona = await _personaRepositorio.ObtPersonaPorIdAsinc(id);
            if (persona == null)
            {
                return NotFound();
            }
            return ToDTO(persona);
        }

        [HttpPost]
        public async Task<ActionResult<PersonaDTO>> AgrePersona(PersonaDTO personaDTO)
        {
            var persona = new Persona
            {
                persona_id = personaDTO.PersonaId,
                persona_nombre = personaDTO.Nombre,
                persona_genero = personaDTO.Genero,
                persona_edad = personaDTO.Edad,
                persona_nip = personaDTO.NIP,
                persona_direccion = personaDTO.Direccion,
                persona_telefono = personaDTO.Telefono
            };
            await _personaRepositorio.AgrePersonaAsinc(persona);
            return CreatedAtAction(nameof(GetPersonaPorId), new { id = persona.persona_id }, ToDTO(persona));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarPersona(int id, PersonaDTO personaDTO)
        {            
            if (id != personaDTO.PersonaId)
            {
                return BadRequest();
            }

            var existingPersona = await _personaRepositorio.ObtPersonaPorIdAsinc(id);
            if (existingPersona == null)
            {
                return NotFound();
            }

            var persona = new Persona
            {
                persona_id = personaDTO.PersonaId,
                persona_nombre = personaDTO.Nombre,
                persona_genero = personaDTO.Genero,
                persona_edad = personaDTO.Edad,
                persona_nip = personaDTO.NIP,
                persona_direccion = personaDTO.Direccion,
                persona_telefono = personaDTO.Telefono
            };

            try 
            {
                await _personaRepositorio.ActualizarPersonaAsinc(persona);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (await _personaRepositorio.ObtPersonaPorIdAsinc(id) == null)
                {
                    return NotFound();
                }
                throw;
            }
            await _personaRepositorio.ActualizarPersonaAsinc(persona);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> BorrarPersona(int id)
        {
            var existingPersona = await _personaRepositorio.ObtPersonaPorIdAsinc(id);
            if (existingPersona == null)
            {
                return NotFound();
            }

            await _personaRepositorio.BorrarPersonaAsinc(id);
            return NoContent();
        }

        private static PersonaDTO ToDTO(Persona persona) => new()
        {
            PersonaId = persona.persona_id,
            Nombre = persona.persona_nombre,
            Genero = persona.persona_genero,
            Edad = persona.persona_edad,
            NIP = persona.persona_nip,
            Direccion = persona.persona_direccion,
            Telefono = persona.persona_telefono
        };
    }
}