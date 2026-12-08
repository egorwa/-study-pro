using System.ComponentModel.DataAnnotations;
using StudyPro.Models;

namespace StudyPro.Features.Assignments;

public sealed class AssignmentInput
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Course { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "A due date is required.")]
    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [EnumDataType(typeof(AssignmentPriority))]
    public AssignmentPriority Priority { get; set; } = AssignmentPriority.Medium;

    [EnumDataType(typeof(AssignmentStatus))]
    public AssignmentStatus Status { get; set; } = AssignmentStatus.NotStarted;
}
