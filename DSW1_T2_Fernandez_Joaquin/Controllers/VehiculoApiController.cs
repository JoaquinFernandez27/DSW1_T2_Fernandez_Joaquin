
using Microsoft.AspNetCore.Mvc;
using DSW1_T2_Fernandez_Joaquin.Models;
using DSW1_T2_Fernandez_Joaquin.Services;

namespace DSW1_T2_Fernandez_Joaquin.Controllers
{
    [ApiController]
    [Route("Vehiculo")]
    public class VehiculoApiController : ControllerBase
    {
        private readonly IVehiculoService _vehiculoService;

        public VehiculoApiController(IVehiculoService vehiculoService)
        {
            _vehiculoService = vehiculoService;
        }

        [HttpGet("Buscar")]
        public IEnumerable<Vehiculo> Buscar(string? marca, string? modelo)
        {
            return _vehiculoService.Buscar(marca ?? "", modelo ?? "");
        }

        [HttpGet("Detalle/{id}")]
        public IActionResult Detalle(int id)
        {
            Vehiculo? vehiculo = _vehiculoService.ObtenerPorId(id);

            if (vehiculo == null)
            {
                return NotFound("Vehículo no encontrado.");
            }

            return Ok(vehiculo);
        }

        [HttpPost("Reservar/{id}")]
        public IActionResult Reservar(int id)
        {
            Vehiculo? vehiculo = _vehiculoService.ObtenerPorId(id);

            if (vehiculo == null)
            {
                return NotFound("Vehículo no encontrado.");
            }

            if (vehiculo.Estado != "Disponible")
            {
                return BadRequest("El vehículo no está disponible para reservar.");
            }

            _vehiculoService.ActualizarEstado(id, "Reservado");

            return Ok("Vehículo reservado correctamente.");
        }

        [HttpPut("FinalizarReserva/{id}")]
        public IActionResult FinalizarReserva(int id)
        {
            Vehiculo? vehiculo = _vehiculoService.ObtenerPorId(id);

            if (vehiculo == null)
            {
                return NotFound("Vehículo no encontrado.");
            }

            if (vehiculo.Estado != "Reservado")
            {
                return BadRequest("El vehículo no tiene una reserva activa.");
            }

            _vehiculoService.ActualizarEstado(id, "Disponible");

            return Ok("Reserva finalizada correctamente. El vehículo está disponible.");
        }
    }
}
