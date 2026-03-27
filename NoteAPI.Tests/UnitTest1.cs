using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoteAPI.Controllers;
using NoteAPI.Data;
using NoteAPI.DTO;
using NoteAPI.Models;

namespace NoteAPI.Tests
{
    namespace NoteAPI.Tests
    {
        public class NoteControllerTests
        {
            private AppDbContext GetInMemoryDbContext()
            {
                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .Options;

                return new AppDbContext(options);
            }

            [Fact]
            public async Task CreateNote_ReturnsCreatedNote_WhenDataIsValid()
            {
                var dbContext = GetInMemoryDbContext();
                var controller = new NoteController(dbContext);

                var dto = new NoteCreateDTO("Test Note", "This is a test content");

                var result = await controller.CreateNote(dto, CancellationToken.None);

                var createdResult = Assert.IsType<CreatedAtActionResult>(result);
                var note = Assert.IsType<Note>(createdResult.Value);
                Assert.Equal(dto.Title, note.Title);
                Assert.Equal(dto.Content, note.Content);
                Assert.NotEqual(Guid.Empty, note.Id);
            }

            [Fact]
            public async Task CreateNote_ReturnsBadRequest_WhenTitleOrContentEmpty()
            {
                var dbContext = GetInMemoryDbContext();
                var controller = new NoteController(dbContext);

                var dto = new NoteCreateDTO("", "");

                var result = await controller.CreateNote(dto, CancellationToken.None);

                var badRequest = Assert.IsType<BadRequestObjectResult>(result);
                Assert.Equal("Title and Content cannot be empty.", badRequest.Value);
            }

            [Fact]
            public async Task GetById_ReturnsNote_WhenNoteExists()
            {
                var dbContext = GetInMemoryDbContext();
                var note = new Note
                {
                    Id = Guid.NewGuid(),
                    Title = "Existing Note",
                    Content = "Some content",
                    CreatedAt = DateTime.UtcNow
                };
                dbContext.Notes.Add(note);
                await dbContext.SaveChangesAsync();

                var controller = new NoteController(dbContext);

                var result = await controller.GetById(note.Id, CancellationToken.None);

                var okResult = Assert.IsType<NoteDTO>(result.Value);
                Assert.Equal(note.Id, okResult.Id);
                Assert.Equal(note.Title, okResult.Title);
            }

            [Fact]
            public async Task GetById_ReturnsNotFound_WhenNoteDoesNotExist()
            {
                var dbContext = GetInMemoryDbContext();
                var controller = new NoteController(dbContext);

                var result = await controller.GetById(Guid.NewGuid(), CancellationToken.None);

                Assert.IsType<NotFoundResult>(result.Result);
            }

            [Fact]
            public async Task GetAll_ReturnsAllNotes_InDescendingOrder()
            {
                var dbContext = GetInMemoryDbContext();

                var note1 = new Note { Id = Guid.NewGuid(), Title = "Note1", Content = "C1", CreatedAt = DateTime.UtcNow.AddMinutes(-5) };
                var note2 = new Note { Id = Guid.NewGuid(), Title = "Note2", Content = "C2", CreatedAt = DateTime.UtcNow };
                dbContext.Notes.AddRange(note1, note2);
                await dbContext.SaveChangesAsync();

                var controller = new NoteController(dbContext);

                var result = await controller.GetAll(CancellationToken.None);

                var notes = Assert.IsType<List<NoteDTO>>(result.Value);
                Assert.Equal(2, notes.Count);
                Assert.Equal("Note2", notes[0].Title);
                Assert.Equal("Note1", notes[1].Title);
            }
        }
    }
}
