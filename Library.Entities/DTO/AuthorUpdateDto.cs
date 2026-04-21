using System.ComponentModel.DataAnnotations;

namespace Library.Entities;

public record AuthorUpdateDto : AuthorManipulation
{
    [Required]
    public int Id { get; init; }
}
