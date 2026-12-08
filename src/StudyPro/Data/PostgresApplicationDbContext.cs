using Microsoft.EntityFrameworkCore;
using StudyPro.Models;

namespace StudyPro.Data;

public sealed class PostgresApplicationDbContext(DbContextOptions<PostgresApplicationDbContext> options)
    : ApplicationDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>()
            .Property(user => user.Dob)
            .HasColumnType("date");

        modelBuilder.Entity<Assignment>()
            .Property(assignment => assignment.DueDate)
            .HasColumnType("date");
    }
}
