namespace DietNET.Models.ViewModels
{
    public class CrearRecetaViewModel
    {
        public int? FkidUsuario { get; set; }

        public string Titulo { get; set; }

        public string Descripcion { get; set; }

        public int? TiempoPreparacionMin { get; set; }

        public int? Comensales { get; set; }

        public List<TipoComida> CheckTiposComida = new List<TipoComida>(); // get  tipos de comida para mostrar en checkbox
        public List<int> TiposComida { get; set; } // para guardar los tipos de comida seleccionados

        public List<Ingrediente> ListaIngredientes = new List<Ingrediente>();
        public List<int> Ingredietes { get; set; }

        public List<Unidade> ListaUnidades = new List<Unidade>();
        public List<int> Unidades { get; set; }

        public List<float> Cantidades { get; set; }

        public List<string> Pasos { get; set; }

        public IFormFile ImagenReceta { get; set; }


    }
}
