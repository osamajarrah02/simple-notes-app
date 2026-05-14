using System.ComponentModel.DataAnnotations;

namespace NotesApi.Dtos;

public class UpdateNoteDto
{
    [Required]
    [MinLength(3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(5)]
    public string Content { get; set; } = string.Empty;
}