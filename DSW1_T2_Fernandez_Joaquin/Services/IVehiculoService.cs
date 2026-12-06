using DSW1_T2_Fernandez_Joaquin.Models;

namespace DSW1_T2_Fernandez_Joaquin.Services
{
    public interface IVehiculoService
    {
        List<Vehiculo> Buscar(string marca, string modelo);

        Vehiculo? ObtenerPorId(int id);

        int ActualizarEstado(int id, string estado);
    }
}

