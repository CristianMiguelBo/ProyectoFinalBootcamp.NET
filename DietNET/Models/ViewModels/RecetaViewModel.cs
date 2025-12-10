namespace DietNET.Models.ViewModels
{
    public class RecetaViewModel
    {
        public Receta recetaDetails { get; set; } = new Receta();
        public bool esFavorita { get; set; }
    }
}
