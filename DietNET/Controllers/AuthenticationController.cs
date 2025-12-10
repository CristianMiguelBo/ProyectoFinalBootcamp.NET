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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                UsuarioDAL dal = new UsuarioDAL(_context);

                Usuario usuario = dal.GetUsuarioLogin(model.Email, model.Password);

                if (usuario != null)
                {
                    HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario);
                    HttpContext.Session.SetString("IDUsuario", usuario.IdUsuario.ToString());
                    HttpContext.Session.SetString("EmailUsuario", usuario.EmailUsuario);
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("LoginError", "Usuario o contraseña incorrectos");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SignUp(SignUpViewModel model)
        {
            if (ModelState.IsValid)
            {
                UsuarioDAL dal = new UsuarioDAL(_context);

                Usuario usuario = new Usuario();

                usuario.NombreUsuario = model.NombreUsuario;
                usuario.EmailUsuario = model.EmailUsuario;

                Usuario usuarioExistente = dal.GetUsuarioLogin(usuario.EmailUsuario, model.Password);

                if (usuarioExistente != null)
                {
                    ModelState.AddModelError("LoginError", "Usuario existente, debe utilizar otro correo");
                    return View(model);
                }

                dal.CreateUsuario(usuario, model.Password);

                Usuario validarCreacion = dal.GetUsuarioLogin(model.EmailUsuario, model.Password);

                if (validarCreacion != null)
                {
                    HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario);
                    HttpContext.Session.SetString("IDUsuario", usuario.IdUsuario.ToString());
                    HttpContext.Session.SetString("EmailUsuario", usuario.EmailUsuario);
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("LoginError", "No se ha podido crear usuario");
            }

            return View(model);
        }

    }
}
