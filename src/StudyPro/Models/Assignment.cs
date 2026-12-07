using System.ComponentModel.DataAnnotations;

namespace StudyPro.Models;

public enum AssignmentStatus
{
    NotStarted,
    InProgress,
    Completed
}

public enum AssignmentPriority
{
    Low,
    Medium,
    High
}

public class Assignment
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Course { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; }

    public AssignmentPriority Priority { get; set; } = AssignmentPriority.Medium;

    public AssignmentStatus Status { get; set; } = AssignmentStatus.NotStarted;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? Owner { get; set; }
}
