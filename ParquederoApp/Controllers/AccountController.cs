using Microsoft.AspNetCore.Mvc;

namespace ParqueaderoApp.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            // Usuarios fijos
            if (email == "admin@gmail.com" && password == "admin1234")
            {
                HttpContext.Session.SetString("UserRole", "Admin");
                return RedirectToAction("Index", "Home");
            }
            else if (email == "user@gmail.com" && password == "user1234")
            {
                HttpContext.Session.SetString("UserRole", "Usuario");
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Credenciales incorrectas";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}

