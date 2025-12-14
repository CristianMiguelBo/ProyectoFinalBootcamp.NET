using System.ComponentModel.DataAnnotations;

namespace DietNET.Models.ViewModels
{
    public class EditarRecetaViewModel
    {
        [Required(ErrorMessage = "El Titulo es obligatorio")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "La Descripción es obligatorio")]
        public string Descripcion { get; set; }

        //[Required(ErrorMessage = "El tiempo de preparación en minutos es obligatorio")]
        public int? TiempoPreparacionMin { get; set; }

        [Required(ErrorMessage = "El número de comensales es obligatorio")]
        public int? Comensales { get; set; }

        //get
        public List<TipoComida> CheckTiposComida = new List<TipoComida>(); // get  tipos de comida para mostrar en checkbox

        public List<RecetaTipoComida> TiposComidaReceta = new List<RecetaTipoComida>();
        //[Required(ErrorMessage = "Elige al menos un tipo de comida")]
        public List<int>? TiposComida { get; set; } // para guardar los tipos de comida seleccionados

        //Get
        public List<Ingrediente> ListaIngredientes = new List<Ingrediente>();

        //[Required(ErrorMessage = "Elige al menos un Ingrediente")]

        public List<RecetaIngrediente> RecetasIngrediente = new List<RecetaIngrediente>();

        public List<int>? Ingredietes { get; set; }

        //get
        public List<Unidade> ListaUnidades = new List<Unidade>();

        //[Required(ErrorMessage = "Elige al menos una Unidad")]
        public List<int>? Unidades { get; set; }

        //[Required(ErrorMessage = "Las cantidades son obligatorias")]
        public List<decimal>? Cantidades { get; set; }

        //[Required(ErrorMessage = "Crea al menos un paso")]
        
        public List<PasoReceta> PasosReceta = new List<PasoReceta>();
        public List<string>? Pasos { get; set; }

        [Required(ErrorMessage = "La imagen es obligatoria")]
        public IFormFile ImagenReceta { get; set; }
        public string ImgRecetaRuta { get; set; }
    }
}
