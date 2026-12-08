using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudyPro.Models;

namespace StudyPro.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Assignment> Assignments => Set<Assignment>();

    public DbSet<StudyNote> StudyNotes => Set<StudyNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Assignment>()
            .HasOne(assignment => assignment.Owner)
            .WithMany(user => user.Assignments)
            .HasForeignKey(assignment => assignment.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Assignment>()
            .HasIndex(assignment => new { assignment.UserId, assignment.DueDate });

        modelBuilder.Entity<StudyNote>()
            .HasOne(note => note.Owner)
            .WithMany(user => user.StudyNotes)
            .HasForeignKey(note => note.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudyNote>()
            .HasIndex(note => new { note.UserId, note.UpdatedAt });
    }
}
