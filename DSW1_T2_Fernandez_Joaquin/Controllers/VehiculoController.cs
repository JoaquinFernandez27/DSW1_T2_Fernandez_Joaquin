using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using DSW1_T2_Fernandez_Joaquin.Models;
using Microsoft.Extensions.Configuration;

namespace DSW1_T2_Fernandez_Joaquin.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly IConfiguration _configuration;

        public VehiculoController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IEnumerable<Vehiculo> ListarVehiculos()
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("usp_ListarVehiculos", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Vehiculo
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Placa = dr["Placa"].ToString(),
                        Marca = dr["Marca"].ToString(),
                        Modelo = dr["Modelo"].ToString(),
                        Anio = Convert.ToInt32(dr["Anio"]),
                        Precio = Convert.ToDecimal(dr["Precio"]),
                        Estado = dr["Estado"].ToString()
                    });
                }

                dr.Close();
            }

            return lista;
        }

        public IActionResult Index()
        {
            return View(ListarVehiculos());
        }

        public IActionResult Crear()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Crear(Vehiculo vehiculo)
        {
            if (string.IsNullOrWhiteSpace(vehiculo.Placa) ||
                string.IsNullOrWhiteSpace(vehiculo.Marca) ||
                string.IsNullOrWhiteSpace(vehiculo.Modelo) ||
                string.IsNullOrWhiteSpace(vehiculo.Estado))
            {
                ModelState.AddModelError("", "Todos los campos son obligatorios.");
            }

            if (vehiculo.Estado != "Disponible" &&
                vehiculo.Estado != "Reservado" &&
                vehiculo.Estado != "Mantenimiento")
            {
                ModelState.AddModelError("Estado", "Seleccione un estado válido.");
            }

            if (!ModelState.IsValid)
            {
                return View(vehiculo);
            }

            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("usp_RegistrarVehiculo", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                cmd.Parameters.AddWithValue("@Anio", vehiculo.Anio);
                cmd.Parameters.AddWithValue("@Precio", vehiculo.Precio);
                cmd.Parameters.AddWithValue("@Estado", vehiculo.Estado);

                cn.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Mensaje"] = "Vehículo registrado correctamente.";

            return RedirectToAction("Index");
        }

    public IActionResult Editar(int id)
    {
        Vehiculo vehiculo = null;

        using (SqlConnection cn = new SqlConnection(
            _configuration.GetConnectionString("DefaultConnection")))
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Vehiculos WHERE Id = @Id", cn);

            cmd.Parameters.AddWithValue("@Id", id);

            cn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                vehiculo = new Vehiculo
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Placa = dr["Placa"].ToString(),
                    Marca = dr["Marca"].ToString(),
                    Modelo = dr["Modelo"].ToString(),
                    Anio = Convert.ToInt32(dr["Anio"]),
                    Precio = Convert.ToDecimal(dr["Precio"]),
                    Estado = dr["Estado"].ToString()
                };
            }

            dr.Close();
        }

        if (vehiculo == null)
        {
            return NotFound();
        }

        return View(vehiculo);
    }


        [HttpPost]
        public IActionResult Editar(Vehiculo vehiculo)
        {
            if (string.IsNullOrWhiteSpace(vehiculo.Placa) ||
                string.IsNullOrWhiteSpace(vehiculo.Marca) ||
                string.IsNullOrWhiteSpace(vehiculo.Modelo) ||
                string.IsNullOrWhiteSpace(vehiculo.Estado))
            {
                ModelState.AddModelError("", "Todos los campos son obligatorios.");
            }

         
            if (vehiculo.Estado != "Disponible" &&
                vehiculo.Estado != "Reservado" &&
                vehiculo.Estado != "Mantenimiento")
            {
                ModelState.AddModelError("Estado", "Seleccione un estado válido.");
            }

            if (!ModelState.IsValid)
            {
                return View(vehiculo);
            }

            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("usp_ActualizarVehiculo", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", vehiculo.Id);
                cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                cmd.Parameters.AddWithValue("@Anio", vehiculo.Anio);
                cmd.Parameters.AddWithValue("@Precio", vehiculo.Precio);
                cmd.Parameters.AddWithValue("@Estado", vehiculo.Estado);

                cn.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Mensaje"] = "Vehículo actualizado correctamente.";

            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("usp_EliminarVehiculo", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Mensaje"] = "Vehículo eliminado correctamente.";

            return RedirectToAction("Index");
        }

    }
}