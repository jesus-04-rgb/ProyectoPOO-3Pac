using Donors777.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Donors777.API.Database
{
    public class BloodDonationDbContext : DbContext
    {
        public BloodDonationDbContext(
            DbContextOptions<BloodDonationDbContext> options
        ) : base(options)
        {
        }

        public DbSet<DonadorEntity> Donadores { get; set; }

        public DbSet<SolicitudSangreEntity> SolicitudesSangre { get; set; }

        public DbSet<CentroDonacionEntity> CentrosDonacion { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // No se pueden registrar dos donadores con el mismo DNI
            modelBuilder.Entity<DonadorEntity>()
                .HasIndex(d => d.DNI)
                .IsUnique();

            // Una solicitud tiene un donador y un donador puede tener muchas solicitudes
            // si borramos el donador la solicitud queda sin donador en lugar de borrarse.
            modelBuilder.Entity<SolicitudSangreEntity>()
                .HasOne(s => s.Donador)
                .WithMany()
                .HasForeignKey(s => s.DonadorId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}