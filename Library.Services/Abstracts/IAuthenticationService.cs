using Library.Entities;
using Library.Entities.DTO;
using Microsoft.AspNetCore.Identity;

namespace Library.Services.Abstracts;

public interface IAuthenticationService
{
    Task<IdentityResult> SRegisterUserAsync(UserRegisterDto userRegisterDto);
    Task<bool> ValidateUserAsync(UserForAuthenticationDto userValidate);
    Task<TokenDto> CreateTokenAsync(bool populateExp);
    Task<TokenDto> RefreshTokenAsync(TokenDto tokenDto);
}
