using DietNET.Models;
using DietNET.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class UsuarioDAL
    {
        private readonly DietNetContext _context;

        public UsuarioDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<Usuario> GetAllUsuarios()
        {
            return _context.Usuarios.ToList();
        }

        public Usuario GetUsuarioById(int? idUsuario)
        {
            // Busca por clave primaria (IdUsuario)
            Usuario? usuario = _context.Usuarios
                .Include(u => u.PlanSemanals)
                .Include(u => u.Receta)
                .Include(u => u.UsuarioAlergenos)
                    .ThenInclude(ua => ua.FkidAlergenoNavigation)
                .Include(u => u.UsuarioRestricciones)
                    .ThenInclude(ur => ur.FkidRestriccionNavigation)
                .Include(u => u.UsuarioRecetaFavorita)
                    .ThenInclude(uf => uf.FkidRecetaNavigation)
                .FirstOrDefault(u => u.IdUsuario == idUsuario);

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
        public void EditarContra(Usuario usuario, string password)
        {
            PasswordHelper.CreatePasswordHash(password, out byte[] passwordHash, out byte[] passwordSalt);

            usuario.PasswordHash = passwordHash;
            usuario.PasswordSalt = passwordSalt;

            _context.Usuarios.Update(usuario);
            _context.SaveChanges();
        }

        public void ActualizarUsuario(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            _context.SaveChanges();
        }

        public void UpdateUsuario(Usuario usuarioMod)
        {
            // todo - Test UpdateUsuario
            Usuario? usuarioUpdated = _context.Usuarios
                .Where(user =>
                user.IdUsuario == usuarioMod.IdUsuario)
                .FirstOrDefault();

            if (usuarioUpdated != null)
                _context.Entry(usuarioUpdated)
                    .CurrentValues.SetValues(usuarioMod);

            _context.SaveChanges();
        }

        public void DeleteUsuario(Usuario usuario)
        {
            // todo - Test DeleteUsuario
            Usuario? usuarioToRemove = _context.Usuarios
                .Where(user =>
                user.IdUsuario == usuario.IdUsuario)
                .FirstOrDefault();

            if (usuarioToRemove != null)
                _context.Remove(usuarioToRemove);

            _context.SaveChanges();
        }

        /*public Usuario ObtenerUsuarioPorEmail(string email)
        {
            return _context.Usuarios
                .Include(u => u.PlanSemanals)
                .Include(u => u.Receta)
                .Include(u => u.UsuarioAlergenos)
                    .ThenInclude(ua => ua.FkidAlergenoNavigation)
                .Include(u => u.UsuarioRestricciones)
                    .ThenInclude(ur => ur.FkidRestriccionNavigation)
                .Include(u => u.UsuarioRecetaFavorita)
                    .ThenInclude(uf => uf.FkidRecetaNavigation)
                .FirstOrDefault(u => u.EmailUsuario == email);
        }*/

        public bool ExisteEmail(string email)
        {
            return _context.Usuarios.Any(u => u.EmailUsuario == email);
        }



    }
}
