using System.ComponentModel.DataAnnotations;

namespace Library.Entities.DTO;

public record LoanUpdateDto : LoanManipulation
{
    [Required]
    public int Id { get; init; }
}