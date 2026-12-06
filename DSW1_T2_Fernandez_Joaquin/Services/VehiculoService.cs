
using DSW1_T2_Fernandez_Joaquin.Models;
using DSW1_T2_Fernandez_Joaquin.Repositories;

namespace DSW1_T2_Fernandez_Joaquin.Services
{
    public class VehiculoService : IVehiculoService
    {
        private readonly IVehiculoRepository _vehiculoRepository;

        public VehiculoService(IVehiculoRepository vehiculoRepository)
        {
            _vehiculoRepository = vehiculoRepository;
        }

        public List<Vehiculo> Buscar(string marca, string modelo)
        {
            return _vehiculoRepository.Buscar(marca, modelo);
        }

        public Vehiculo? ObtenerPorId(int id)
        {
            return _vehiculoRepository.ObtenerPorId(id);
        }

        public int ActualizarEstado(int id, string estado)
        {
            return _vehiculoRepository.ActualizarEstado(id, estado);
        }
    }
}
