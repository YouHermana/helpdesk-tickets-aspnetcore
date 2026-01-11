using HelpDeskTickets.Web.Data;
using HelpDeskTickets.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace HelpDeskTickets.Web.Controllers
{
    [Authorize] // 👈 Solo usuarios logueados
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TicketsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Tickets
        public async Task<IActionResult> Index()
        {
            // Id del usuario logueado (claim)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                return RedirectToAction("Login", "Account");

            int idUsuario = int.Parse(userIdClaim);

            // Traer solo los tickets creados por este usuario
            var misTickets = await _context.Tickets
                .Where(t => t.IdUsuarioCreador == idUsuario)
                .OrderByDescending(t => t.FechaCreacion)
                .ToListAsync();

            return View(misTickets);
        }

        // GET: /Tickets/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ticket ticket)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                return RedirectToAction("Login", "Account");

            int idUsuario = int.Parse(userIdClaim);

            if (!ModelState.IsValid)
            {
                return View(ticket);
            }

            ticket.IdUsuarioCreador = idUsuario;
            ticket.FechaCreacion = DateTime.Now;
            ticket.Estado = "PENDIENTE";
            ticket.Prioridad = "MEDIA";

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // LISTA PARA ADMIN: ve todos los tickets
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Admin()
        {
            var tickets = await _context.Tickets
                .Include(t => t.UsuarioCreador)
                .OrderByDescending(t => t.FechaCreacion)
                .ToListAsync();

            return View(tickets);
        }

        // GET: /Tickets/Edit/5  (solo admin)
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Edit(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.UsuarioCreador)
                .FirstOrDefaultAsync(t => t.IdTicket == id);

            if (ticket == null)
                return NotFound();

            return View(ticket);
        }

        // POST: /Tickets/Edit/5
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdTicket,Estado,Prioridad")] Ticket model)
        {
            if (id != model.IdTicket)
                return NotFound();

            // Buscamos el ticket real en BD
            var ticketDb = await _context.Tickets.FindAsync(id);

            if (ticketDb == null)
                return NotFound();

            // ✅ Solo actualizamos Estado y Prioridad
            ticketDb.Estado = model.Estado;
            ticketDb.Prioridad = model.Prioridad;

            // NO usamos _context.Update(model);
            await _context.SaveChangesAsync();

            // Volvemos al panel admin
            return RedirectToAction(nameof(Admin));
        }

    }
}
