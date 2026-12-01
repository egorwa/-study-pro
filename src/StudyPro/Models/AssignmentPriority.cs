using System.ComponentModel.DataAnnotations;

namespace StudyPro.Models;

public enum AssignmentPriority
{
    [Display(Name = "Low")]    Low = 0,
    [Display(Name = "Medium")] Medium = 1,
    [Display(Name = "High")]   High = 2
}