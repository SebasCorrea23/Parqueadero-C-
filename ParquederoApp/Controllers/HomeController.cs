using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParqueaderoApp.Data;
using System.Linq;

namespace ParqueaderoApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Contar motos y carros actualmente dentro
            var motosOcupadas = _context.Registros
                .Include(r => r.Vehiculo)
                .Count(r => r.Vehiculo.Tipo == Models.TipoVehiculo.Moto && r.HoraSalida == null);

            var carrosOcupados = _context.Registros
                .Include(r => r.Vehiculo)
                .Count(r => r.Vehiculo.Tipo == Models.TipoVehiculo.Carro && r.HoraSalida == null);

            int limite = 20;

            // Pasar datos a la vista
            ViewBag.MotosDisponibles = limite - motosOcupadas;
            ViewBag.CarrosDisponibles = limite - carrosOcupados;
            ViewBag.Limite = limite;

            return View();
        }
        public IActionResult Ingresos()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == null)
                return RedirectToAction("Login", "Account");

            // Solo registros cerrados
            var registrosCerrados = _context.Registros
                .Include(r => r.Vehiculo)
                .Where(r => r.HoraSalida != null)
                .ToList();

            // Total recaudado
            var totalRecaudado = registrosCerrados.Sum(r => r.TotalPagar ?? 0);

            // Cantidad de vehículos
            var cantidadVehiculos = registrosCerrados.Count();

            // Total de horas
            var totalHoras = registrosCerrados.Sum(r =>
            {
                var horas = Math.Ceiling((r.HoraSalida.Value - r.HoraEntrada).TotalHours);
                return horas;
            });

            // Conteo por tipo de vehículo
            var totalCarros = registrosCerrados.Count(r => r.Vehiculo.Tipo == Models.TipoVehiculo.Carro);
            var totalMotos = registrosCerrados.Count(r => r.Vehiculo.Tipo == Models.TipoVehiculo.Moto);

            // Enviar a la vista
            ViewBag.TotalRecaudado = totalRecaudado;
            ViewBag.CantidadVehiculos = cantidadVehiculos;
            ViewBag.TotalHoras = totalHoras;
            ViewBag.TotalCarros = totalCarros;
            ViewBag.TotalMotos = totalMotos;

            return View();
        }

    }
}

