using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoteAPI.Data;
using NoteAPI.DTO;
using NoteAPI.Models;

namespace NoteAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NoteController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public NoteController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateNote([FromBody] NoteCreateDTO dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(dto.Title) || string.IsNullOrEmpty(dto.Content))
            {
                return BadRequest("Title and Content cannot be empty.");
            }

            var note = new Note
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            _appDbContext.Notes.Add(note);
            await _appDbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<NoteDTO>> GetById(Guid id, CancellationToken ct)
        {
            var note = await _appDbContext.Notes.FirstOrDefaultAsync(n => n.Id == id, ct);
            if (note == null)
            {
                return NotFound();
            }
            return new NoteDTO(note.Id, note.Title, note.Content, note.CreatedAt);
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<NoteDTO>>> GetAll(CancellationToken ct)
        {
            var notes = await _appDbContext.Notes
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NoteDTO(n.Id, n.Title, n.Content, n.CreatedAt))
                .ToListAsync(ct);
            return notes;
        }
    }
}
