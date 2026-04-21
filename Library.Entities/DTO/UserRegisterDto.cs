using System.ComponentModel.DataAnnotations;

namespace Library.Entities;

public record UserRegisterDto
{
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz.")]
    public string Username { get; init; }
    [Required(ErrorMessage = "Parola alanı boş bırakılamaz.")]
    public string Password { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public ICollection<string> Roles { get; init; }
}
