using System.Net.Http;
using System.Net.Http.Json;
using Entitidades;
using Repositorios;
using System.Text.Json;
using System.Threading.Tasks;
using System.Runtime.InteropServices.JavaScript;

namespace Logic
{
    public class MovimientosLogica
    {
        private static readonly HttpClient clienteHttp = new HttpClient();
        private readonly IClienteRepositorio _clienteRepositorio;
        public MovimientosLogica(IClienteRepositorio clienteRepositorio)
        {
            _clienteRepositorio = clienteRepositorio;
        }

        public async Task<string> RegistrarMovimientoAsync(MovimientosDTO movimientosDTO)
        {
            // Aquí se implementaría la lógica para registrar un movimiento.
            // Existe el cliente al que se le quiere registrar el movimiento.
            if (movimientosDTO == null)
            {
                return "Los datos del movimiento son inválidos.";
            }

            if (movimientosDTO.CuentasId <= 0)
            {
                return "El ID de la cuenta es inválido.";
            }

            var respuestaCuenta = await clienteHttp.GetAsync($"https://localhost:7729/api/cuentas/{movimientosDTO.CuentasId}");
            if (!respuestaCuenta.IsSuccessStatusCode)
            {
                return "Cuenta no encontrada.";
            }
            var cuenta = await respuestaCuenta.Content.ReadFromJsonAsync<CuentasDTO>();
            if (cuenta == null)
            {
                return "Cuenta no encontrada.";
            }
            var cliente = await _clienteRepositorio.ObtClientePorIdAsinc(cuenta.ClienteId);
            if (cliente == null)
            {
                return "Cliente no encontrado.";
            }

            // La cuenta del cliente debe existir y estar activa.
            if (cliente.cliente_estado != true)
            {
                return "La cuenta del cliente no está activa.";
            }

            // Validar que el monto del movimiento sea positivo.
            if (movimientosDTO.MovimientosMonto <= 0)
            {
                
                // Verificar el saldo de la cuenta
                if (cuenta == null || cuenta.CuentasSaldo < -movimientosDTO.MovimientosMonto)
                {
                    return "Saldo insuficiente en la cuenta.";
                }

                }
            // Asignar el saldo del movimiento
            movimientosDTO.MovimientosSaldo = cuenta.CuentasSaldo + movimientosDTO.MovimientosMonto;

            // Actualizar el saldo de la cuenta
            cuenta.CuentasSaldo = movimientosDTO.MovimientosSaldo;
            
            var response = await clienteHttp.PutAsJsonAsync($"https://localhost:7729/api/cuentas/{cuenta.CuentasId}", cuenta);
            if (!response.IsSuccessStatusCode)
            {
                return "Error al actualizar el saldo de la cuenta.";
            }

            // Registrar el movimiento
            response = await clienteHttp.PostAsJsonAsync("https://localhost:7729/api/movimientos", movimientosDTO);

            if (response.IsSuccessStatusCode)
            {
                return "Movimiento registrado exitosamente.";
            }
            else
            {
                return "Error al registrar el movimiento.";
            }
        }

        public async Task<String> ObtReporteMovimientos(DateTime fechaInicio, DateTime fechaFin, int clienteId)
        {
            var resultado = new List<IEnumerable<MovimientosDTO>>();

            // Obtiene las cuentas del cliente
            var cuentas = await clienteHttp.GetAsync($"https://localhost:7729/api/cuentas/cliente/?clienteId={clienteId}");
            if (!cuentas.IsSuccessStatusCode)
            {
                return "No se encontraron cuentas para el cliente especificado.";
            }

            var cuentasCliente = await cuentas.Content.ReadFromJsonAsync<IEnumerable<CuentasDTO>>();
            if (cuentasCliente == null || !cuentasCliente.Any())
            {
                return "No se encontraron cuentas para el cliente especificado.";
            }

            // Obtiene los movimientos para cada cuenta del cliente dentro del rango de fechas
            foreach (var cuenta in cuentasCliente)
            {
                var movimientos = await ObtMovimientosPorFechaYCuenta(fechaInicio, fechaFin, cuenta.CuentasId);
                if (movimientos != null && movimientos.Any())
                {
                    resultado.Add(movimientos);
                }
            }
            return JsonSerializer.Serialize(resultado);
        }

        public async Task<IEnumerable<MovimientosDTO>> ObtMovimientosPorFechaYCuenta(DateTime fechaInicio, DateTime fechaFin, int cuentasId)
        {
            // Aquí se implementaría la lógica para obtener los movimientos por fecha y cliente.
            // Se asume que existe un endpoint en el API que permite filtrar movimientos por fecha y cliente.
            var response = await clienteHttp.GetAsync($"https://localhost:7729/api/movimientos?fechaInicio={fechaInicio:yyyy-MM-dd}&fechaFin={fechaFin:yyyy-MM-dd}&clienteId={cuentasId}");

            if (!response.IsSuccessStatusCode)
            {
                return Enumerable.Empty<MovimientosDTO>();
            }
            var respuestaMovs = await response.Content.ReadFromJsonAsync<IEnumerable<MovimientosDTO>>();
            return respuestaMovs ?? Enumerable.Empty<MovimientosDTO>();
        }
    }
}