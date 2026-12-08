using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyPro.Data;
using StudyPro.Features.Assignments;
using StudyPro.Models;

namespace StudyPro.Controllers;

[ApiController]
[Authorize]
[AutoValidateAntiforgeryToken]
[Route("api/assignments")]
public sealed class AssignmentsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public AssignmentsController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<Assignment>>> GetAssignments(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        return await _db.Assignments
            .AsNoTracking()
            .Where(assignment => assignment.UserId == userId)
            .OrderBy(assignment => assignment.DueDate)
            .ToListAsync(cancellationToken);
    }

    [HttpGet("antiforgery")]
    public IActionResult GetAntiforgeryToken([FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { requestToken = tokens.RequestToken });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Assignment>> GetAssignment(int id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var assignment = await _db.Assignments.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);

        return assignment is null ? NotFound() : assignment;
    }

    [HttpPost]
    public async Task<ActionResult<Assignment>> CreateAssignment(
        AssignmentInput input, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var assignment = new Assignment
        {
            Title = input.Title.Trim(),
            Course = input.Course.Trim(),
            Description = input.Description.Trim(),
            DueDate = input.DueDate!.Value.Date,
            Priority = input.Priority,
            Status = input.Status,
            CompletedAt = input.Status == AssignmentStatus.Completed ? DateTime.UtcNow : null,
            UserId = userId
        };

        _db.Assignments.Add(assignment);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetAssignment), new { id = assignment.Id }, assignment);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAssignment(
        int id, AssignmentInput input, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var assignment = await _db.Assignments
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);

        if (assignment is null)
            return NotFound();

        assignment.Title = input.Title.Trim();
        assignment.Course = input.Course.Trim();
        assignment.Description = input.Description.Trim();
        assignment.DueDate = input.DueDate!.Value;
        assignment.Priority = input.Priority;
        assignment.CompletedAt = input.Status == AssignmentStatus.Completed
            ? assignment.Status == AssignmentStatus.Completed ? assignment.CompletedAt : DateTime.UtcNow
            : null;
        assignment.Status = input.Status;

        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAssignment(int id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var assignment = await _db.Assignments
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);

        if (assignment is null)
            return NotFound();

        _db.Assignments.Remove(assignment);
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private string? GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
}
