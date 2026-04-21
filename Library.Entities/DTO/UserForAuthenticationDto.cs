using System.ComponentModel.DataAnnotations;

namespace Library.Entities.DTO;

public record UserForAuthenticationDto
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
    public string Username { get; init; }
    [Required(ErrorMessage = "Parola zorunludur.")]
    public string Password { get; init; }

}