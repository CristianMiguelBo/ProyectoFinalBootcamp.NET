namespace DietNET.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Receta> listaRecetas { get; set; } = new List<Receta>();

        public string Busqueda { get; set; } = " ";



    }
}
