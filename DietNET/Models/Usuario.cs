using Microsoft.AspNetCore.Identity;

namespace DietNET.Models
{
    public class Usuario
        {
            public int IdUsuario { get; set; }
            public string NombreCompleto { get; set; }
            public byte[] PasswordHash { get; set; }
            public byte[] PasswordSalt { get; set; }
            public string Email { get; set; }
            
        public Usuario()
        {
                           
        }

        public Usuario(int idUsuario, string nombreCompleto, byte[] passwordHash, byte[] passwordSalt, string email)
        {
            this.IdUsuario = idUsuario;
            this.NombreCompleto = nombreCompleto;
            this.PasswordHash = passwordHash;
            this.PasswordSalt = passwordSalt;
            this.Email = email;

        }



        public Usuario(string nombreCompleto, byte[] passwordHash, byte[] passwordSalt, string email)
        {
            this.NombreCompleto = nombreCompleto;
            this.PasswordHash = passwordHash;
            this.PasswordSalt = passwordSalt;
            this.Email = email;
           
        }
    }
}
        





