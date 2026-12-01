using Microsoft.EntityFrameworkCore;
using StudyPro.Data;
using StudyPro.Models;

namespace StudyPro.Features.Assignments;

public interface IAssignmentService
{
    Task<IReadOnlyList<Assignment>> GetMineAsync(Guid userId, CancellationToken ct = default);
    Task<Assignment?> GetMineByIdAsync(Guid userId, Guid id, CancellationToken ct = default);
    Task<(Assignment? Assignment, string? Error)> CreateAsync(Guid userId, AssignmentInput input, CancellationToken ct = default);
    Task<(Assignment? Assignment, string? Error)> UpdateAsync(Guid userId, Guid id, AssignmentInput input, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid userId, Guid id, CancellationToken ct = default);
}

public sealed class AssignmentService : IAssignmentService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public AssignmentService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

    public async Task<IReadOnlyList<Assignment>> GetMineAsync(Guid userId, CancellationToken ct = default)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        return await db.Assignments
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.DueDate)
            .ToListAsync(ct);
    }

    public async Task<Assignment?> GetMineByIdAsync(Guid userId, Guid id, CancellationToken ct = default)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        return await db.Assignments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId, ct);
    }

    public async Task<(Assignment? Assignment, string? Error)> CreateAsync(Guid userId, AssignmentInput input, CancellationToken ct = default)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);

        var assignment = new Assignment
        {
            Title       = input.Title.Trim(),
            Course      = input.Course.Trim(),
            Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim(),
            DueDate     = input.DueDate.Date,
            Priority    = input.Priority,
            Status      = input.Status,
            UserId      = userId
        };

        try
        {
            db.Assignments.Add(assignment);
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return (null, "Something went wrong saving your assignment. Please try again.");
        }

        return (assignment, null);
    }

    public async Task<(Assignment? Assignment, string? Error)> UpdateAsync(Guid userId, Guid id, AssignmentInput input, CancellationToken ct = default)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);

        // Ownership filter — if ID belongs to another user, this returns null
        var assignment = await db.Assignments
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId, ct);

        if (assignment is null)
            return (null, "Assignment not found.");

        assignment.Title       = input.Title.Trim();
        assignment.Course      = input.Course.Trim();
        assignment.Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim();
        assignment.DueDate     = input.DueDate.Date;
        assignment.Priority    = input.Priority;
        assignment.Status      = input.Status;

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return (null, "Something went wrong updating your assignment. Please try again.");
        }

        return (assignment, null);
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid id, CancellationToken ct = default)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);

        var assignment = await db.Assignments
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId, ct);

        if (assignment is null) return false;

        db.Assignments.Remove(assignment);
        await db.SaveChangesAsync(ct);
        return true;
    }
}