using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.Dal;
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
            //if (ModelState.IsValid)
            //{
            //    UsuarioDAL dal = new UsuarioDAL(_context);

            //    Usuario usuario = dal.GetUsuarioLogin(model.Email, model.Password);

            //    if(usuario != null)
            //    {
            //        HttpContext.Session.SetString("NombreCompleto", usuario.NombreCompleto);
            //        return RedirectToAction("Index", "Home");
            //    }

            //    ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
            //}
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
            //if (ModelState.IsValid)
            //{
            //    UsuarioDal dal = new UsuarioDal();
            //    Usuario usuario = new Usuario();

            //    usuario.NombreCompleto = model.NombreCompleto;
            //    usuario.Email = model.Email;

            //    Usuario usuarioExistente = dal.GetUsuarioLogin(usuario.Email, model.Password);

            //    if (usuarioExistente != null)
            //    {
            //        ModelState.AddModelError("", "Usuario existente");
            //        return View(model);
            //    }

            //    dal.CreateUsuario(usuario, model.Password);

            //    Usuario validarCreacion = dal.GetUsuarioLogin(model.Email, model.Password);

            //    if (validarCreacion != null)
            //    {
            //        HttpContext.Session.SetString("NombreCompleto", usuario.NombreCompleto);
            //        return RedirectToAction("Index", "Home");
            //    }

            //    ModelState.AddModelError("", "No se ha podido crear usuario");
            //}

            return View(model);
        }

    }
}
