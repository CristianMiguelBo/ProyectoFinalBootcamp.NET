using System.ComponentModel.DataAnnotations;

namespace DietNET.Models.ViewModels
{
    public class EditarPerfilViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        [Display(Name = "Correo electrónico")]
        [StringLength(100, ErrorMessage = "El correo no puede exceder los 100 caracteres")]
        public string EmailUsuario { get; set; }

        [StringLength(100, ErrorMessage = "El correo no puede exceder los 100 caracteres")]
        public string? DescripcionUsuario { get; set; }
    }
}
