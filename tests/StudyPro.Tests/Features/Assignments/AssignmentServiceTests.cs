using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StudyPro.Data;
using StudyPro.Features.Assignments;
using StudyPro.Models;
using Xunit;

namespace StudyPro.Tests.Features.Assignments;

public sealed class AssignmentServiceTests
{
    [Fact]
    public async Task AssignmentCrudIsRestrictedToTheOwningStudent()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();
        db.Users.AddRange(CreateUser("student-1"), CreateUser("student-2"));
        await db.SaveChangesAsync();

        var service = new AssignmentService(db);
        await service.CreateAsync("student-1", ValidInput());

        var created = Assert.Single(await service.GetMineAsync("student-1"));
        Assert.Equal("Read Chapter 1", created.Title);
        Assert.Equal("CSE-325", created.Course);
        Assert.Equal("Prepare notes", created.Description);
        Assert.Null(created.CompletedAt);
        Assert.Empty(await service.GetMineAsync("student-2"));
        Assert.Null(await service.GetMineByIdAsync(created.Id, "student-2"));

        var unauthorizedUpdate = await service.UpdateAsync(created.Id, "student-2", ValidInput("Changed"));
        var unauthorizedDelete = await service.DeleteAsync(created.Id, "student-2");

        Assert.False(unauthorizedUpdate);
        Assert.False(unauthorizedDelete);
        Assert.Equal("Read Chapter 1", (await service.GetMineByIdAsync(created.Id, "student-1"))?.Title);

        var ownerUpdate = await service.UpdateAsync(created.Id, "student-1", ValidInput("  Updated title  "));
        Assert.True(ownerUpdate);
        Assert.Equal("Updated title", (await service.GetMineByIdAsync(created.Id, "student-1"))?.Title);

        var ownerDelete = await service.DeleteAsync(created.Id, "student-1");
        Assert.True(ownerDelete);
        Assert.Empty(await service.GetMineAsync("student-1"));
    }

    [Fact]
    public async Task CompletingAndReopeningAssignmentSetsAndClearsCompletionTime()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();
        db.Users.Add(CreateUser("student-1"));
        await db.SaveChangesAsync();

        var service = new AssignmentService(db);
        await service.CreateAsync("student-1", ValidInput());
        var created = Assert.Single(await service.GetMineAsync("student-1"));

        var completedInput = ValidInput();
        completedInput.Status = AssignmentStatus.Completed;
        Assert.True(await service.UpdateAsync(created.Id, "student-1", completedInput));
        Assert.NotNull((await service.GetMineByIdAsync(created.Id, "student-1"))?.CompletedAt);

        var reopenedInput = ValidInput();
        reopenedInput.Status = AssignmentStatus.InProgress;
        Assert.True(await service.UpdateAsync(created.Id, "student-1", reopenedInput));
        Assert.Null((await service.GetMineByIdAsync(created.Id, "student-1"))?.CompletedAt);
    }

    private static ApplicationUser CreateUser(string id) =>
        new()
        {
            Id = id,
            UserName = id,
            NormalizedUserName = id.ToUpperInvariant(),
            Name = "Test",
            LastName = "Student",
            Dob = new DateTime(2000, 1, 1)
        };

    private static AssignmentInput ValidInput(string title = "  Read Chapter 1  ") =>
        new()
        {
            Title = title,
            Course = " CSE-325 ",
            Description = " Prepare notes ",
            DueDate = new DateTime(2026, 12, 9),
            Priority = AssignmentPriority.Medium,
            Status = AssignmentStatus.NotStarted
        };
}
