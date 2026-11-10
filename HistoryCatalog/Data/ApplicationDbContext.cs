using HistoryCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace HistoryCatalog.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Institution> Institutions => Set<Institution>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<Exhibit> Exhibits => Set<Exhibit>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<HistoricalPeriod> HistoricalPeriods => Set<HistoricalPeriod>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Collection>()
            .HasOne(c => c.Institution).WithMany(i => i.Collections)
            .HasForeignKey(c => c.InstitutionId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Exhibit>()
            .HasOne(e => e.Collection).WithMany(c => c.Exhibits)
            .HasForeignKey(e => e.CollectionId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Exhibit>()
            .HasOne(e => e.Category).WithMany(c => c.Exhibits)
            .HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Exhibit>()
            .HasOne(e => e.HistoricalPeriod).WithMany(p => p.Exhibits)
            .HasForeignKey(e => e.HistoricalPeriodId).OnDelete(DeleteBehavior.Restrict);
    }
}

