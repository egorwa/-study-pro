using StudyPro.Features.Assignments;
using StudyPro.Models;
using Xunit;

namespace StudyPro.Tests.Features.Assignments;

public sealed class AssignmentScheduleTests
{
    private static readonly DateTime Today = new(2026, 12, 8);

    [Fact]
    public void UpcomingIncludesTodayAndSeventhDayButExcludesCompletedAndLaterWork()
    {
        var assignments = new[]
        {
            CreateAssignment(1, Today.AddDays(-1)),
            CreateAssignment(2, Today),
            CreateAssignment(3, Today.AddDays(7)),
            CreateAssignment(4, Today.AddDays(8)),
            CreateAssignment(5, Today.AddDays(2), AssignmentStatus.Completed)
        };

        var result = AssignmentSchedule.GetUpcoming(assignments, Today);

        Assert.Equal(new[] { 2, 3 }, result.Select(assignment => assignment.Id));
    }

    [Fact]
    public void UpcomingOrdersByDueDateAndRespectsMaximumCount()
    {
        var assignments = new[]
        {
            CreateAssignment(1, Today.AddDays(3)),
            CreateAssignment(2, Today.AddDays(1)),
            CreateAssignment(3, Today)
        };

        var result = AssignmentSchedule.GetUpcoming(assignments, Today, maximumCount: 2);

        Assert.Equal(new[] { 3, 2 }, result.Select(assignment => assignment.Id));
    }

    [Fact]
    public void OverdueExcludesCompletedAssignmentsAndOrdersOldestFirst()
    {
        var assignments = new[]
        {
            CreateAssignment(1, Today.AddDays(-1)),
            CreateAssignment(2, Today.AddDays(-5)),
            CreateAssignment(3, Today.AddDays(-3), AssignmentStatus.Completed),
            CreateAssignment(4, Today)
        };

        var result = AssignmentSchedule.GetOverdue(assignments, Today);

        Assert.Equal(new[] { 2, 1 }, result.Select(assignment => assignment.Id));
    }

    [Fact]
    public void RecentlyCompletedUsesCompletionTimeAndExcludesOpenWork()
    {
        var assignments = new[]
        {
            CreateAssignment(1, Today, AssignmentStatus.Completed, completedAt: Today.AddDays(-1)),
            CreateAssignment(2, Today, AssignmentStatus.Completed, completedAt: Today),
            CreateAssignment(3, Today, AssignmentStatus.InProgress)
        };

        var result = AssignmentSchedule.GetRecentlyCompleted(assignments, maximumCount: 1);

        Assert.Equal(2, Assert.Single(result).Id);
    }

    private static Assignment CreateAssignment(
        int id,
        DateTime dueDate,
        AssignmentStatus status = AssignmentStatus.NotStarted,
        DateTime? completedAt = null) =>
        new()
        {
            Id = id,
            Title = $"Assignment {id}",
            Course = "CSE-325",
            Description = "Test assignment",
            DueDate = dueDate,
            Status = status,
            CompletedAt = completedAt,
            UserId = "student-1"
        };
}
