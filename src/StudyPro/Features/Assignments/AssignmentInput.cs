using System.ComponentModel.DataAnnotations;
using StudyPro.Models;

namespace StudyPro.Features.Assignments;

public sealed class AssignmentInput
{
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Course is required.")]
    [StringLength(100, MinimumLength = 1)]
    public string Course { get; set; } = "";

    [StringLength(2000, ErrorMessage = "Description is too long (max 2000).")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Due date is required.")]
    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);

    [Required]
    public AssignmentPriority Priority { get; set; } = AssignmentPriority.Medium;

    [Required]
    public AssignmentStatus Status { get; set; } = AssignmentStatus.NotStarted;

    public string? GeneralError { get; set; }
}