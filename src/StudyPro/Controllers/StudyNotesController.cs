using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyPro.Data;

namespace StudyPro.Controllers;

[Authorize]
public sealed class StudyNotesController(ApplicationDbContext db) : Controller
{
    [HttpPost("/notes/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var note = await db.StudyNotes.SingleOrDefaultAsync(
            item => item.Id == id && item.UserId == userId,
            cancellationToken);
        if (note is null)
        {
            return NotFound();
        }

        db.StudyNotes.Remove(note);
        await db.SaveChangesAsync(cancellationToken);
        return Redirect("/notes");
    }
}
