using Dominio.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructura.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets: representan las tablas
        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Mesa> Mesas { get; set; } = null!;
        public DbSet<Reserva> Reservas { get; set; } = null!;
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Rol> Roles { get; set; } = null!;
        public DbSet<Reporte> Reportes { get; set; } = null!;
        public DbSet<Notificacion> Notificaciones { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ======== RELACIONES ENTRE ENTIDADES ========

            // Cliente → Reserva (1:N)
            modelBuilder.Entity<Cliente>()
                .HasMany(c => c.Reservas)
                .WithOne(r => r.Cliente)
                .HasForeignKey(r => r.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Mesa → Reserva (1:N)
            modelBuilder.Entity<Mesa>()
                .HasMany(m => m.Reservas)
                .WithOne(r => r.Mesa)
                .HasForeignKey(r => r.MesaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Reserva → Notificacion (1:N)
            modelBuilder.Entity<Reserva>()
                .HasMany(r => r.Notificaciones)
                .WithOne(n => n.Reserva)
                .HasForeignKey(n => n.ReservaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Rol → Usuario (1:N)
            modelBuilder.Entity<Rol>()
                .HasMany(r => r.Usuarios)
                .WithOne(u => u.Rol)
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Restrict);

            // ======== CONFIGURACIONES ADICIONALES ========

            // Generar GUID automáticamente al crear entidades nuevas
            modelBuilder.Entity<Cliente>()
                .Property(c => c.Id)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<Mesa>()
                .Property(m => m.Id)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<Reserva>()
                .Property(r => r.Id)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<Usuario>()
                .Property(u => u.Id)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<Rol>()
                .Property(r => r.Id)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<Reporte>()
                .Property(r => r.Id)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<Notificacion>()
                .Property(n => n.Id)
                .HasDefaultValueSql("NEWID()");

            // Estados por defecto
            modelBuilder.Entity<Mesa>()
                .Property(m => m.Estado)
                .HasDefaultValue("Disponible");

            modelBuilder.Entity<Reserva>()
                .Property(r => r.Estado)
                .HasDefaultValue("Reservada");

            // Índices y restricciones adicionales
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Correo)
                .IsUnique();
        }
    }
}