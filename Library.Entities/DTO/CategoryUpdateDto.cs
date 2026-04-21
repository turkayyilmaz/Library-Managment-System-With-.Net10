using System.ComponentModel.DataAnnotations;

namespace Library.Entities.DTO;

public record CategoryUpdateDto : CategoryManipulation
{
    [Required]
    public int Id { get; init; }
}