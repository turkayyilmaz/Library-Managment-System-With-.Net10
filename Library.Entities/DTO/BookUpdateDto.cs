using System.ComponentModel.DataAnnotations;

namespace Library.Entities.DTO;

public record BookUpdateDto : BookManipulation
{
    [Required]
    public int Id {get; init;}
}