using DietNET.Models;

namespace DietNET.DAL
{
    public class UsuarioDAL
    {
        private readonly DietNetContext _context;

        public UsuarioDAL(DietNetContext context)
        {
            _context = context;
        }

        public void GetAllUsuarios()
        {
            var usuarios = _context.Usuarios.ToList();

        }
    }
}
