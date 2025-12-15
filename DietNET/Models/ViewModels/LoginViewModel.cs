using System.ComponentModel.DataAnnotations;

namespace DietNET.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        //[EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido")] // TODO: Descomentar
        [Display(Name = "Correo electrónico")]
        [StringLength(100, ErrorMessage = "El correo no puede superar los 100 caracteres")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        [StringLength(50, MinimumLength = 6,
            ErrorMessage = "La contraseña debe tener entre 6 y 50 caracteres")]
        public string Password { get; set; } = string.Empty;
    }
}
