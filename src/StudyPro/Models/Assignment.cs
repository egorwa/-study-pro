using System.ComponentModel.DataAnnotations;

namespace StudyPro.Models;

public class Assignment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Course { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; }

    [Required]
    public AssignmentPriority Priority { get; set; } = AssignmentPriority.Medium;

    [Required]
    public AssignmentStatus Status { get; set; } = AssignmentStatus.NotStarted;

    [Required]
    public Guid UserId { get; set; }

    public User User { get; set; } = default!;
}