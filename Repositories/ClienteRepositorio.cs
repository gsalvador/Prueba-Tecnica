using Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorios
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        private readonly AplicacionContextoDb _contexto;

        public ClienteRepositorio(AplicacionContextoDb contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Cliente>> ObtClientesAsinc()
        {
            return await _contexto.Clientes.ToListAsync();
        }

        public async Task AgreClienteAsinc(Cliente cliente)
        {
            _contexto.Clientes.Add(cliente);
            await _contexto.SaveChangesAsync();
        }
        public async Task<Cliente?> ObtClientePorIdAsinc(int id)
        {
            return await _contexto.Clientes.FindAsync(id);
        }
        public async Task ActualizarClienteAsinc(Cliente cliente)
        {
            _contexto.Clientes.Update(cliente);
            await _contexto.SaveChangesAsync();
        }
        public async Task BorrarClienteAsinc(int id)
        {
            var cliente = await _contexto.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _contexto.Clientes.Remove(cliente);
                await _contexto.SaveChangesAsync();
            }
        }
    }
}