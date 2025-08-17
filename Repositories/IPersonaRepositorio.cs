using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorios
{
    public interface IPersonaRepositorio
    {
        Task<List<Persona>> ObtPersonasAsinc();
        Task<Persona?> ObtPersonaPorIdAsinc(int id);
        Task AgrePersonaAsinc(Persona persona);
        Task ActualizarPersonaAsinc(Persona persona);
        Task BorrarPersonaAsinc(int id);
    }

}