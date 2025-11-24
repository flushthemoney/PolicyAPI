using Microsoft.EntityFrameworkCore;
using PolicyNotesService.Core.Entities;

namespace PolicyNotesService.Infrastructure.Data;

/// <summary>
/// Database context for PolicyNotes
/// </summary>
public class PolicyNotesDbContext : DbContext
{
    public PolicyNotesDbContext(DbContextOptions<PolicyNotesDbContext> options)
        : base(options)
    {
    }

    public DbSet<PolicyNote> PolicyNotes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PolicyNote>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.PolicyNumber)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.Property(e => e.Note)
                .IsRequired()
                .HasMaxLength(2000);
            
            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasIndex(e => e.PolicyNumber);
        });
    }
}
