using DietNET.Models;
using DietNET.Models.Dal;
using DietNET.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class AuthenticationController : Controller
    {
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                UsuarioDal dal = new UsuarioDal();
                Usuario usuario = dal.GetUsuarioLogin(model.Username, model.Password);

                if(usuario != null)
                {
                    HttpContext.Session.SetString("Username", usuario.UserName);
                    return RedirectToAction("Index", "Home");
                }
                /*if (model.Username == "admin" && model.Password == "password") // Ejemplo de validación
                {
                    HttpContext.Session.SetString("Username", model.Username);
                    return RedirectToAction("Index", "Home");
                }*/
                ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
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
                UsuarioDal dal = new UsuarioDal();
                Usuario usuario = new Usuario();

                usuario.UserName = model.Username;
                usuario.Pwd = model.Password;

                Usuario validarCreacion = dal.CreateUsuario(model.Username, model.Password);

                if (validarCreacion != null)
                {
                    HttpContext.Session.SetString("Username", usuario.UserName);
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "No se ha podido crear usuario");
            }

            return View(model);
        }
    }
}
