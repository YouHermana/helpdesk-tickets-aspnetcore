using HelpDeskTickets.Web.Models; // ajusta al namespace real
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace HelpDeskTickets.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- SEED: ROLES ----------
            modelBuilder.Entity<Rol>().HasData(
                new Rol { IdRol = 1, Nombre = "ADMIN" },
                new Rol { IdRol = 2, Nombre = "EMPLEADO" }
            );

            // ---------- SEED: USUARIOS ----------
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    IdUsuario = 1,
                    NombreCompleto = "Administrador General",
                    Correo = "admin@empresa.com",
                    // OJO: esto NO está hasheado todavía, luego lo mejoramos
                    PasswordHash = "admin123",
                    Activo = true,
                    IdRol = 1
                },
                new Usuario
                {
                    IdUsuario = 2,
                    NombreCompleto = "Empleado Demo",
                    Correo = "empleado@empresa.com",
                    PasswordHash = "empleado123",
                    Activo = true,
                    IdRol = 2
                }
            );
        }
    }
}