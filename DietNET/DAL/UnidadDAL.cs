using DietNET.Models;

namespace DietNET.DAL
{
    public class UnidadDAL
    {
        private readonly DietNetContext _context;

        public UnidadDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<Unidade> GetAllUnidad()
        {
            return _context.Unidades.ToList();
        }

        public Unidade GetUnidadById(int? idUnidad)
        {
            Unidade? unidad = _context.Unidades
                .FirstOrDefault(u => u.IdUnidad == idUnidad);
            return unidad;
        }
    }
}
