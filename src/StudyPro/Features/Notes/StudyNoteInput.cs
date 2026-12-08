using System.ComponentModel.DataAnnotations;

namespace StudyPro.Features.Notes;

public sealed class StudyNoteInput
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string Content { get; set; } = string.Empty;
}
