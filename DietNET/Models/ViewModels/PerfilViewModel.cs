namespace DietNET.Models.ViewModels
{
    public class PerfilViewModel
    {

        public Usuario usuarioActivo { get; set; } = new Usuario();

        public int TotalRecetas { get; set; }
        public int TotalFavoritas { get; set; }
        public int TotalMeGusta { get; set; }

        public List<Receta> RecetasUsuario { get; set; } = new List<Receta>();

        public List<Receta> RecetasFavoritas { get; set; } = new();


    }
}
