using StudyPro.Models;

namespace StudyPro.Features.Assignments;

public static class AssignmentSchedule
{
    public static bool IsOverdue(Assignment assignment, DateTime today) =>
        assignment.Status != AssignmentStatus.Completed
        && assignment.DueDate.Date < today.Date;

    public static bool IsUpcoming(Assignment assignment, DateTime today) =>
        assignment.Status != AssignmentStatus.Completed
        && assignment.DueDate.Date >= today.Date
        && assignment.DueDate.Date <= today.Date.AddDays(7);

    public static IReadOnlyList<Assignment> GetUpcoming(
        IEnumerable<Assignment> assignments,
        DateTime today,
        int maximumCount = int.MaxValue) =>
        maximumCount <= 0
            ? []
            : assignments
                .Where(assignment => IsUpcoming(assignment, today))
                .OrderBy(assignment => assignment.DueDate)
                .Take(maximumCount)
                .ToArray();

    public static IReadOnlyList<Assignment> GetOverdue(
        IEnumerable<Assignment> assignments,
        DateTime today) =>
        assignments
            .Where(assignment => IsOverdue(assignment, today))
            .OrderBy(assignment => assignment.DueDate)
            .ToArray();

    public static IReadOnlyList<Assignment> GetRecentlyCompleted(
        IEnumerable<Assignment> assignments,
        int maximumCount = 5) =>
        maximumCount <= 0
            ? []
            : assignments
                .Where(assignment => assignment.Status == AssignmentStatus.Completed)
                .OrderByDescending(assignment => assignment.CompletedAt ?? assignment.CreatedAt)
                .Take(maximumCount)
                .ToArray();
}
