using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Diagnostics;

namespace PrimeraWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString;

        // El constructor recibe la configuración por Inyección de Dependencias
        public HomeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public IActionResult Index()
        {
            try
            {
                // Intentamos abrir la conexión con ADO.NET puro
                using (MySqlConnection conexion = new MySqlConnection(_connectionString))
                {
                    conexion.Open();

                    // Si conecta con éxito, enviamos el mensaje verde
                    ViewBag.MensajeConexion = "¡Conexión Web exitosa a MySQL usando appsettings.json!";
                    ViewBag.EstiloConexion = "success";
                }
            }
            catch (Exception ex)
            {
                // Si falla, capturamos el error en rojo
                ViewBag.MensajeConexion = "Error de conexión: " + ex.Message;
                ViewBag.EstiloConexion = "danger";
            }

            return View();
        }
    }
}