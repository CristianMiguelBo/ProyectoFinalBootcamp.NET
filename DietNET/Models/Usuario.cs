namespace DietNET.Models
{
    public class Usuario
        {
            public int IdUsuario { get; set; }
            public string UserName { get; set; }
            public string Pwd { get; set; }
            public string Apellido { get; set; }
            public string Email { get; set; }
            public DateTime? FechaNacimiento { get; set; }
            public string Telefono { get; set; }
            public string Direccion { get; set; }
            public string Ciudad { get; set; }
            public string Estado { get; set; }
            public string CodigoPostal { get; set; }
            public DateTime FechaRegistro { get; set; }
            public bool Activo { get; set; }

        // 1. CONSTRUCTOR POR DEFECTO (Vacío)
        // Permite crear un objeto sin pasar argumentos, ej: new Usuario();
        public Usuario()
        {
            
            FechaRegistro = DateTime.Now; 
            Activo = true;                 
        }

        public Usuario(string userName, string pwd)
        {
            this.UserName = userName;
            this.Pwd = pwd;
        }

        public Usuario(string userName, string pwd, string apellido, string email,
                       DateTime? fechaNacimiento, string telefono, string direccion,
                       string ciudad, string estado, string codigoPostal, bool activo)
        {
            this.UserName = userName;
            this.Pwd = pwd;
            this.Apellido = apellido;
            this.Email = email;
            this.FechaNacimiento = fechaNacimiento;
            this.Telefono = telefono;
            this.Direccion = direccion;
            this.Ciudad = ciudad;
            this.Estado = estado;
            this.CodigoPostal = codigoPostal;
            this.FechaRegistro = DateTime.Now;
            this.Activo = activo;
        }
    }
}
        





