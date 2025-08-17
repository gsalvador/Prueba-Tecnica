using Microsoft.AspNetCore.Mvc;
using Entitidades;
using Repositorios;
using Models;
using Microsoft.EntityFrameworkCore;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteRepositorio _clienteRepositorio;

        public ClienteController(IClienteRepositorio clienteRepositorio)
        {
            _clienteRepositorio = clienteRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClienteDTO>>> ObtClientes()
        {
            var clientes = await _clienteRepositorio.ObtClientesAsinc();
            return Ok(clientes.Select(c => ToDTO(c)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClienteDTO>> ObtClientePorId(int id)
        {
            var cliente = await _clienteRepositorio.ObtClientePorIdAsinc(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return Ok(ToDTO(cliente));
        }

        [HttpPost]
        public async Task<ActionResult<ClienteDTO>> AgreCliente(ClienteDTO clienteDTO)
        {
            var cliente = new Cliente
            {
                cliente_id = clienteDTO.ClienteId,
                cliente_clave = clienteDTO.Clave,
                cliente_estado = clienteDTO.Estado,
                persona_id = clienteDTO.PersonaId
            };
            await _clienteRepositorio.AgreClienteAsinc(cliente);
            return CreatedAtAction(nameof(ObtClientePorId), new { id = cliente.cliente_id }, ToDTO(cliente));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarCliente(int id, ClienteDTO clienteDTO)
        {
            if (id != clienteDTO.ClienteId)
            {
                return BadRequest();
            }

            var existingCliente = await _clienteRepositorio.ObtClientePorIdAsinc(id);
            if (existingCliente == null)
            {
                return NotFound();
            }

            existingCliente.cliente_clave = clienteDTO.Clave;
            existingCliente.cliente_estado = clienteDTO.Estado;
            existingCliente.persona_id = clienteDTO.PersonaId;


            await _clienteRepositorio.ActualizarClienteAsinc(existingCliente);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> BorrarCliente(int id)
        {
            var cliente = await _clienteRepositorio.ObtClientePorIdAsinc(id);
            if (cliente == null)
            {
                return NotFound();
            }

            await _clienteRepositorio.BorrarClienteAsinc(id);
            return NoContent();
        }
        private ClienteDTO ToDTO(Cliente cliente)
        {
            return new ClienteDTO
            {
                ClienteId = cliente.cliente_id,
                Clave = cliente.cliente_clave,
                Estado = cliente.cliente_estado,
                PersonaId = cliente.persona_id
            };
        }
    }
}