using System.ComponentModel.DataAnnotations;
namespace DietNET.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El campo Usuario es obligatorio")]
        [Display(Name = "Nombre de Usuario")]
        public string Username { get; set; }

        [Required(ErrorMessage = "El campo Contraseña es obligatorio")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }
    }
}
