using System.ComponentModel.DataAnnotations;

namespace StudyPro.Models;

public enum AssignmentStatus
{
    [Display(Name = "Not Started")] NotStarted = 0,
    [Display(Name = "In Progress")] InProgress = 1,
    [Display(Name = "Completed")]   Completed = 2
}