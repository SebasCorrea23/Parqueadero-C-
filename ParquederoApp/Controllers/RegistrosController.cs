using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParqueaderoApp.Data;
using ParqueaderoApp.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;

namespace ParqueaderoApp.Controllers
{
    public class RegistrosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistrosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Registros (con búsqueda por placa)
        public IActionResult Index(string searchString)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == null)
                return RedirectToAction("Login", "Account");

            var registros = _context.Registros
                .Include(r => r.Vehiculo)
                .OrderByDescending(r => r.HoraEntrada)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                registros = registros.Where(r => r.Placa.Contains(searchString));
            }

            return View(registros.ToList());
        }

        // GET: Registros/Details/5
        public IActionResult Details(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == null)
                return RedirectToAction("Login", "Account");

            var registro = _context.Registros
                .Include(r => r.Vehiculo)
                .FirstOrDefault(r => r.Id == id);

            if (registro == null) return NotFound();

            return View(registro);
        }

        // GET: Registros/Create
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View();
        }

        // POST: Registros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string Placa)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == null)
                return RedirectToAction("Login", "Account");

            var vehiculo = _context.Vehiculos.FirstOrDefault(v => v.Placa == Placa);
            if (vehiculo == null) return NotFound();

            // Verificar si ya tiene un registro abierto
            var registroAbierto = _context.Registros
                .FirstOrDefault(r => r.Placa == vehiculo.Placa && r.HoraSalida == null);

            if (registroAbierto != null)
            {
                TempData["Error"] = "El vehículo ya está dentro del parqueadero.";
                return RedirectToAction(nameof(Index));
            }

            var registro = new Registro
            {
                Placa = vehiculo.Placa,
                HoraEntrada = DateTime.Now,
                Tarifa = vehiculo.Tipo == TipoVehiculo.Carro ? 2000 : 1500
            };

            _context.Registros.Add(registro);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // POST: Registrar salida de un vehículo
        public IActionResult RegistrarSalida(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == null)
                return RedirectToAction("Login", "Account");

            var registro = _context.Registros
                .Include(r => r.Vehiculo)
                .FirstOrDefault(r => r.Id == id);

            if (registro == null) return NotFound();

            if (registro.HoraSalida == null)
            {
                registro.HoraSalida = DateTime.Now;

                // Calcular horas (mínimo 1 hora)
                var horas = (int)Math.Ceiling((registro.HoraSalida.Value - registro.HoraEntrada).TotalHours);
                if (horas == 0) horas = 1;

                registro.TotalPagar = horas * registro.Tarifa;

                _context.Update(registro);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Details), new { id = registro.Id });
        }
    }
}
