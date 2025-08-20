using CARS.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace CARS.Api.Data;
public class CarsDbContext : DbContext
{
    public CarsDbContext(DbContextOptions<CarsDbContext> options) : base(options) {}

    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<Victim> Victims => Set<Victim>();
    public DbSet<Suspect> Suspects => Set<Suspect>();
    public DbSet<Agency> Agencies => Set<Agency>();
    public DbSet<Officer> Officers => Set<Officer>();
    public DbSet<Evidence> Evidence => Set<Evidence>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<Case> Cases => Set<Case>();
    public DbSet<CaseIncident> CaseIncidents => Set<CaseIncident>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<CaseIncident>().HasKey(ci => new { ci.CaseId, ci.IncidentId });
        b.Entity<CaseIncident>()
            .HasOne(ci => ci.Case).WithMany(c => c.CaseIncidents).HasForeignKey(ci => ci.CaseId);
        b.Entity<CaseIncident>() 
            .HasOne(ci => ci.Incident).WithMany(i => i.CaseIncidents).HasForeignKey(ci => ci.IncidentId);

        b.Entity<Incident>().Property(i => i.Status).HasMaxLength(40);
        b.Entity<Report>().Property(r => r.Status).HasMaxLength(40);
    }
}
