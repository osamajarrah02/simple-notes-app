using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NotesApi.Models;
using NotesApi.Services;
using NotesApi.Dtos;

namespace NotesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly NoteService _noteService;

        public NotesController(NoteService noteService)
        {
            _noteService = noteService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetNotes()
        {
            return Ok(_noteService.GetAllNotes());
        }

        [HttpGet("{noteId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetNoteById(int noteId)
        {
            var note = _noteService.GetNoteById(noteId);
            if(note == null)
            {
                return NotFound();
            }

            return Ok(note);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddNote(CreateNoteDto createNoteDto)
        {
            var note = _noteService.Add(createNoteDto);

            return CreatedAtAction(
                nameof(GetNoteById),
                new { noteId = note.NoteId },
                note
            );
        }

        [HttpPut("{noteId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateNote(int noteId, UpdateNoteDto updatedNoteDto)
        {
            var note = _noteService.Update(noteId, updatedNoteDto);

            if (note == null)
            {
                return NotFound();
            }

            return Ok(note);
        }

        [HttpDelete("{noteId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteNoteById(int noteId)
        {
            var delete = _noteService.DeleteNote(noteId);
            if (!delete)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
