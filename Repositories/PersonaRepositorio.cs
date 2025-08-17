using Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorios
{
    public class PersonaRepositorio : IPersonaRepositorio
    {
        private readonly AplicacionContextoDb _contexto;

        public PersonaRepositorio(AplicacionContextoDb contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Persona>> ObtPersonasAsinc()
        {
            return await _contexto.Personas.ToListAsync();
        }

        public async Task<Persona?> ObtPersonaPorIdAsinc(int id)
        {
            return await _contexto.Personas.FindAsync(id);
        }

        public async Task AgrePersonaAsinc(Persona persona)
        {
            _contexto.Personas.Add(persona);
            await _contexto.SaveChangesAsync();
        }

        public async Task ActualizarPersonaAsinc(Persona persona)
        {
            _contexto.Personas.Update(persona);
            await _contexto.SaveChangesAsync();
        }

        public async Task BorrarPersonaAsinc(int id)
        {
            var persona = await ObtPersonaPorIdAsinc(id);
            if (persona != null)
            {
                _contexto.Personas.Remove(persona);
                await _contexto.SaveChangesAsync();
            }
        }
    }
}
