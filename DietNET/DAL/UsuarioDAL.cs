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

        public Usuario GetUsuarioById(int idUsuario)
        {
            // Busca por clave primaria (IdUsuario)
            var usuario = _context.Usuarios.Find(idUsuario);

            return usuario; // Devuelve null si no existe
        }

        public Usuario GetUsuarioLogin(string email, string pwd)
        {
            // Buscar usuario por email
            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.EmailUsuario == email);

            if (usuario == null)
                return null;

            // Verificar contraseña
            bool isValid = PasswordHelper.VerifyPasswordHash(
                pwd,
                usuario.PasswordHash,
                usuario.PasswordSalt
            );

            if (!isValid)
                return null;

            return usuario;
        }
        public void CreateUsuario(Usuario usuario, string password)
        {
            PasswordHelper.CreatePasswordHash(password, out byte[] passwordHash, out byte[] passwordSalt);

            usuario.PasswordHash = passwordHash;
            usuario.PasswordSalt = passwordSalt;

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }

    }
}
