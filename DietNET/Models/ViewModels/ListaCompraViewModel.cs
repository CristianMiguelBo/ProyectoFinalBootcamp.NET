namespace DietNET.Models.ViewModels
{
    public class ListaCompraViewModel
    {
        public List<RecetaIngredienteCompra> ListaCompraIngredientes = new List<RecetaIngredienteCompra>();

        public string NombreUsuario { get; set; }

        public string FechaInicioSemana { get; set; }
    }
}
public class RecetaIngredienteCompra
{
    public string NombreIngredientes { get; set; }
    public decimal? Cantidad { get; set; }
    public string DescripcionUnidad { get; set; }
}