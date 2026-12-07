using Microsoft.EntityFrameworkCore;
using StudyPro.Data;
using StudyPro.Models;

namespace StudyPro.Features.Assignments;

public interface IAssignmentService
{
    Task<IReadOnlyList<Assignment>> GetMineAsync(string userId, CancellationToken cancellationToken = default);
    Task<Assignment?> GetMineByIdAsync(int id, string userId, CancellationToken cancellationToken = default);
    Task CreateAsync(string userId, AssignmentInput input, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, string userId, AssignmentInput input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string userId, CancellationToken cancellationToken = default);
}

public sealed class AssignmentService(ApplicationDbContext db) : IAssignmentService
{
    public async Task<IReadOnlyList<Assignment>> GetMineAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await db.Assignments
            .AsNoTracking()
            .Where(assignment => assignment.UserId == userId)
            .OrderBy(assignment => assignment.DueDate)
            .ToListAsync(cancellationToken);
    }

    public Task<Assignment?> GetMineByIdAsync(
        int id,
        string userId,
        CancellationToken cancellationToken = default)
    {
        return db.Assignments
            .AsNoTracking()
            .SingleOrDefaultAsync(
                assignment => assignment.Id == id && assignment.UserId == userId,
                cancellationToken);
    }

    public async Task CreateAsync(
        string userId,
        AssignmentInput input,
        CancellationToken cancellationToken = default)
    {
        db.Assignments.Add(new Assignment
        {
            Title = input.Title.Trim(),
            Course = input.Course.Trim(),
            Description = input.Description.Trim(),
            DueDate = input.DueDate!.Value.Date,
            Priority = input.Priority,
            Status = input.Status,
            CompletedAt = input.Status == AssignmentStatus.Completed ? DateTime.UtcNow : null,
            UserId = userId
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        int id,
        string userId,
        AssignmentInput input,
        CancellationToken cancellationToken = default)
    {
        var assignment = await db.Assignments.SingleOrDefaultAsync(
            item => item.Id == id && item.UserId == userId,
            cancellationToken);

        if (assignment is null)
        {
            return false;
        }

        assignment.Title = input.Title.Trim();
        assignment.Course = input.Course.Trim();
        assignment.Description = input.Description.Trim();
        assignment.DueDate = input.DueDate!.Value.Date;
        assignment.Priority = input.Priority;
        assignment.CompletedAt = assignment.Status == AssignmentStatus.Completed
            ? assignment.CompletedAt
            : input.Status == AssignmentStatus.Completed ? DateTime.UtcNow : null;
        assignment.Status = input.Status;

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var assignment = await db.Assignments.SingleOrDefaultAsync(
            item => item.Id == id && item.UserId == userId,
            cancellationToken);

        if (assignment is null)
        {
            return false;
        }

        db.Assignments.Remove(assignment);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
