using System.ComponentModel.DataAnnotations;
namespace HelpDeskTickets.Web.Models
{
    // Rol.cs
    public class Rol
    {
        [Key] // 👈 PK explícita
        public int IdRol { get; set; }
        public string Nombre { get; set; } = string.Empty;

        public ICollection<Usuario>? Usuarios { get; set; }
    }

}
