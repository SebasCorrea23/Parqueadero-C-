using Microsoft.AspNetCore.Mvc;
using ParqueaderoApp.Data;
using ParqueaderoApp.Models;
using System.Linq;

namespace ParqueaderoApp.Controllers
{
    public class VehiculosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VehiculosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Vehiculos (con búsqueda por placa)
        public IActionResult Index(string searchString)
        {
            var vehiculos = _context.Vehiculos.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                vehiculos = vehiculos.Where(v => v.Placa.Contains(searchString));
            }

            return View(vehiculos.ToList());
        }

        // GET: Vehiculos/Details/5
        public IActionResult Details(string id)
        {
            if (id == null) return NotFound();

            var vehiculo = _context.Vehiculos.FirstOrDefault(v => v.Placa == id);
            if (vehiculo == null) return NotFound();

            return View(vehiculo);
        }

        // GET: Vehiculos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Vehiculos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Vehiculo vehiculo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vehiculo);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(vehiculo);
        }

        // GET: Vehiculos/Edit/5
        public IActionResult Edit(string id)
        {
            if (id == null) return NotFound();

            var vehiculo = _context.Vehiculos.FirstOrDefault(v => v.Placa == id);
            if (vehiculo == null) return NotFound();

            return View(vehiculo);
        }

        // POST: Vehiculos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, Vehiculo vehiculo)
        {
            if (id != vehiculo.Placa) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(vehiculo);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(vehiculo);
        }

        // GET: Vehiculos/Delete/5
        public IActionResult Delete(string id)
        {
            if (id == null) return NotFound();

            var vehiculo = _context.Vehiculos.FirstOrDefault(v => v.Placa == id);
            if (vehiculo == null) return NotFound();

            return View(vehiculo);
        }

        // POST: Vehiculos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var vehiculo = _context.Vehiculos.FirstOrDefault(v => v.Placa == id);
            if (vehiculo != null)
            {
                _context.Vehiculos.Remove(vehiculo);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
