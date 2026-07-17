using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Api.Services;

namespace SafeVault.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly INotesService _notesService;

        public NotesController(INotesService notesService)
        {
            _notesService = notesService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetMyNotes()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized("Invalid user ID in token.");

            var notes = await _notesService.GetNotesByUserIdAsync(userId);
            return Ok(notes);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateNote([FromBody] CreateNoteRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Content))
                return BadRequest("Title and Content are required.");

            if (request.Title.Length > 200)
                return BadRequest("Title must not exceed 200 characters.");

            if (request.Content.Length > 10000)
                return BadRequest("Content must not exceed 10,000 characters.");

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized("Invalid user ID in token.");

            var note = await _notesService.CreateNoteAsync(userId, request.Title, request.Content);
            return CreatedAtAction(nameof(GetMyNotes), new { id = note.Id }, note);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllNotes()
        {
            var notes = await _notesService.GetAllNotesAsync();
            return Ok(notes);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            bool deleted = await _notesService.DeleteNoteAsync(id);
            if (!deleted)
                return NotFound("Note not found.");

            return Ok(new { message = "Note deleted successfully." });
        }
    }

    public class CreateNoteRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
