using System.ComponentModel.DataAnnotations;
using StudyPro.Features.Assignments;
using StudyPro.Features.Notes;
using Xunit;

namespace StudyPro.Tests.Features.Assignments;

public sealed class AssignmentInputValidationTests
{
    [Fact]
    public void AssignmentInputRequiresTitleCourseDescriptionAndDueDate()
    {
        var input = new AssignmentInput();

        var errors = Validate(input);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(input.Title)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(input.Course)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(input.Description)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(input.DueDate)));
    }

    [Fact]
    public void AssignmentInputRejectsFieldsLongerThanTheirLimits()
    {
        var input = new AssignmentInput
        {
            Title = new string('t', 101),
            Course = "CSE-325",
            Description = "Description",
            DueDate = new DateTime(2026, 12, 9)
        };

        var errors = Validate(input);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(input.Title)));
    }

    [Fact]
    public void StudyNoteInputRequiresTitleAndContent()
    {
        var input = new StudyNoteInput();

        var errors = Validate(input);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(input.Title)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(input.Content)));
    }

    private static IReadOnlyList<ValidationResult> Validate(object instance)
    {
        var errors = new List<ValidationResult>();
        Validator.TryValidateObject(instance, new ValidationContext(instance), errors, validateAllProperties: true);
        return errors;
    }
}
