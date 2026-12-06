using Microsoft.Data.SqlClient;
using DSW1_T2_Fernandez_Joaquin.Models;

namespace DSW1_T2_Fernandez_Joaquin.Repositories
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly IConfiguration _configuration;

        public VehiculoRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<Vehiculo> Buscar(string marca, string modelo)
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(
                    @"SELECT * FROM Vehiculos
                      WHERE Marca LIKE @Marca
                      AND Modelo LIKE @Modelo", cn);

                cmd.Parameters.AddWithValue("@Marca", "%" + (marca ?? "") + "%");
                cmd.Parameters.AddWithValue("@Modelo", "%" + (modelo ?? "") + "%");

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Vehiculo
                    {
                        Id = dr.GetInt32(0),
                        Placa = dr.GetString(1),
                        Marca = dr.GetString(2),
                        Modelo = dr.GetString(3),
                        Anio = dr.GetInt32(4),
                        Precio = dr.GetDecimal(5),
                        Estado = dr.GetString(6)
                    });
                }
            }

            return lista;
        }

        public Vehiculo? ObtenerPorId(int id)
        {
            Vehiculo? vehiculo = null;

            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Vehiculos WHERE Id = @Id", cn);

                cmd.Parameters.AddWithValue("@Id", id);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    vehiculo = new Vehiculo
                    {
                        Id = dr.GetInt32(0),
                        Placa = dr.GetString(1),
                        Marca = dr.GetString(2),
                        Modelo = dr.GetString(3),
                        Anio = dr.GetInt32(4),
                        Precio = dr.GetDecimal(5),
                        Estado = dr.GetString(6)
                    };
                }
            }

            return vehiculo;
        }

        public int ActualizarEstado(int id, string estado)
        {
            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Vehiculos SET Estado = @Estado WHERE Id = @Id", cn);

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Estado", estado);

                return cmd.ExecuteNonQuery();
            }
        }
    }
}
