using Entitidades;
using Logic;
using Microsoft.AspNetCore.Mvc;
using Repositorios;


namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovimientosController : ControllerBase
    {
        // Aquí irían las acciones del controlador para manejar los movimientos.
        // Por ejemplo, métodos para obtener, agregar, actualizar y eliminar movimientos.
        static readonly HttpClient cliente = new HttpClient();
        private readonly IClienteRepositorio _clienteRepositorio;
        public MovimientosController(IClienteRepositorio clienteRepositorio)
        {
            _clienteRepositorio = clienteRepositorio;
        }

        // Ejemplo de un método GET:
        [HttpGet]
        public async Task<IActionResult> AgreMovimientos(MovimientosDTO movimientosDTO)
        {
            // Validación de datos del DTO
            if (movimientosDTO == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Lógica para registrar movimientos
            var logica = new MovimientosLogica(_clienteRepositorio); // Pasa el repositorio necesario
            var resultado = await logica.RegistrarMovimientoAsync(movimientosDTO);
            if (resultado != "Movimiento registrado con éxito.")
            {
                return BadRequest(resultado);
            }
            return Ok(); // Retorna una respuesta exitosa
                         // Otros métodos como POST, PUT, DELETE se agregarían aquí.
        }

        [HttpGet]
        public async Task<IActionResult> ReporteMovimientos(ReporteDTO reporteDTO)
        {
            // Aquí se implementaría la lógica para generar un reporte de movimientos.
            // Por ejemplo, llamar a un repositorio que maneje los movimientos y filtre por fecha y cliente.
            var logica = new MovimientosLogica(_clienteRepositorio);
            var movimientos = await logica.ObtReporteMovimientos(reporteDTO.FechaInicio, reporteDTO.FechaFin, reporteDTO.ClienteId);
            if (movimientos == "No se encontraron cuentas para el cliente especificado.")
            {
                return BadRequest(movimientos);
            }
            return Ok(movimientos); // Retorna el reporte de movimientos
        }
    } 
}