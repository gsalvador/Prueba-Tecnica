using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorios
{
    public interface IClienteRepositorio
    {
        Task<List<Cliente>> ObtClientesAsinc();
        Task<Cliente?> ObtClientePorIdAsinc(int id);
        Task AgreClienteAsinc(Cliente cliente);
        Task ActualizarClienteAsinc(Cliente cliente);
        Task BorrarClienteAsinc(int id);
    }
}