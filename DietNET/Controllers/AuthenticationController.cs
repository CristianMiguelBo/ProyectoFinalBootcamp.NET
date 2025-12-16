using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly DietNetContext _context;

        public AuthenticationController(DietNetContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            UsuarioDAL dal = new UsuarioDAL(_context);
            Usuario usuario = dal.GetUsuarioLogin(model.Email, model.Password);

            if (usuario == null)
            {
                ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos");
                return View(model);
            }

            HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario);
            HttpContext.Session.SetInt32("IDUsuario", usuario.IdUsuario);
            HttpContext.Session.SetString("EmailUsuario", usuario.EmailUsuario);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SignUp(SignUpViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            UsuarioDAL dal = new UsuarioDAL(_context);

            if (dal.ExisteEmail(model.EmailUsuario))
            {
                ModelState.AddModelError(nameof(model.EmailUsuario),
                    "Ya existe un usuario con este correo");
                return View(model);
            }

            Usuario usuario = new Usuario
            {
                NombreUsuario = model.NombreUsuario,
                EmailUsuario = model.EmailUsuario
            };

            dal.CreateUsuario(usuario, model.Password);

            HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario);
            HttpContext.Session.SetInt32("IDUsuario", usuario.IdUsuario);
            HttpContext.Session.SetString("EmailUsuario", usuario.EmailUsuario);

            return RedirectToAction("Index", "Home");
        }
    }
}
