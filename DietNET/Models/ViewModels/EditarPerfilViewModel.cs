using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace DietNET.Models.ViewModels
{
    public class EditarPerfilViewModel
    {
        [Display(Name = "Nombre de usuario")]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        [Display(Name = "Correo electrónico")]
        [StringLength(100, ErrorMessage = "El correo no puede exceder los 100 caracteres")]
        public string EmailUsuario { get; set; }

        [Display(Name = "Descripción")]
        [StringLength(100, ErrorMessage = "El correo no puede exceder los 100 caracteres")]
        public string? DescripcionUsuario { get; set; }

        [Display(Name = "Contraseña")]
        [DataType(DataType.Password)]
        [StringLength(255, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string? Password { get; set; }

        [ValidateNever]
        public Usuario usuarioActivo { get; set; } = new Usuario();

        public IFormFile? FotoPerfil { get; set; }

    }
}
