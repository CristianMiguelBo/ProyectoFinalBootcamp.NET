namespace DietNET.Models.ViewModels
{
    public class CalendarioViewModel
    {
        public DateOnly? PrimerDia { get; set; }
        public DateOnly? UltimoDia { get; set; }

        public string Mes { get; set; }
        public List<EntradaPlane> EntradasPlan { get; set; }
        public List<EntradaPlane> EntradasPlanSemanaActual { get; set; }
        public List<PlanSemanal> PlanesSemanales { get; set; }
        public PlanSemanal PlanSemanalActual { get; set; }

        public List<DiaSemana> DiasDeLaSetmana { get; set; }
        public List<TipoComida> TipoComidas { get; set; }

        // recetas del usuario y favoritas
        public List<Receta> bibliotecaRecetas { get; set; }

    }
}
