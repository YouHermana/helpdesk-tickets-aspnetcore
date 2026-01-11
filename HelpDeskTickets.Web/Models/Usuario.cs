
using System.ComponentModel.DataAnnotations;

namespace HelpDeskTickets.Web.Models
{
    public class Usuario
    {
        [Key] // 👈 PK explícita
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;

        // FK a Rol
        public int IdRol { get; set; }
        public Rol? Rol { get; set; }

        // Un usuario puede crear muchos tickets
        public ICollection<Ticket>? TicketsCreados { get; set; }

        // 🔴 ELIMINA esta línea por ahora:
        // public ICollection<Ticket>? TicketsAtendidos { get; set; }
    }
}