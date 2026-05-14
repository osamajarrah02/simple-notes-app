using Microsoft.AspNetCore.Http.HttpResults;
using NotesApi.Models;
using NotesApi.Dtos;

namespace NotesApi.Services
{
    public class NoteService
    {
        private static List<Note> notes = new()
        {
           new Note
           {
               NoteId = 1,
               Title = "First Note",
               Content = "This is the content of the first note."
           },
           new Note
           {
               NoteId = 2,
               Title = "Second Note",
               Content = "This is the content of the second note."
           }
        };

        public List<Note> GetAllNotes()
        {
             return notes;
        }

        public Note? GetNoteById(int noteId)
        {
            return notes.FirstOrDefault(n => n.NoteId == noteId);
        }

        public Note Add(CreateNoteDto createNoteDto)
        {
            var newNote = new Note
            {
                NoteId = notes.Max(n => n.NoteId) + 1,
                Title = createNoteDto.Title,
                Content = createNoteDto.Content
            };

            notes.Add(newNote);

            return newNote;
        }

        public Note? Update(int noteId, UpdateNoteDto updatedNoteDto)
        {
            var note = notes.FirstOrDefault(n => n.NoteId == noteId);

            if (note == null)
            {
                return null;
            }

            note.Title = updatedNoteDto.Title;
            note.Content = updatedNoteDto.Content;

            return note;
        }

        public bool DeleteNote(int noteId)
        {
            var note = notes.FirstOrDefault(n => n.NoteId == noteId);
            if(note == null)
            {
                return false;
            }

            notes.Remove(note);

            return true;
        }
    }
}
