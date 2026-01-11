using System.ComponentModel.DataAnnotations;

namespace HelpDeskTickets.Web.Models
{
    // Ticket.cs
    public class Ticket
    {
        [Key]
        public int IdTicket { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "El título no puede tener más de 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(1000, ErrorMessage = "La descripción no puede tener más de 1000 caracteres")]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required]
        public string Estado { get; set; } = "PENDIENTE";

        [Required]
        public string Prioridad { get; set; } = "MEDIA";

        public int IdUsuarioCreador { get; set; }
        public Usuario? UsuarioCreador { get; set; }
        // 🔴 ELIMINA esto por ahora:
        // public int? IdUsuarioAtiende { get; set; }
        // public Usuario? UsuarioAtiende { get; set; }
    }
}
