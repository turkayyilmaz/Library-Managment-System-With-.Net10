using Library.Entities;
using Library.Entities.DTO;
using Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.Presentation.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IServiceManager _service;
    public AuthController(IServiceManager service)
    {
        _service = service;
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegisterDto userRegisterDto)
    {
        var result = await _service.AuthenticationService.SRegisterUserAsync(userRegisterDto);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.TryAddModelError(error.Code, error.Description);
            }
            return BadRequest(ModelState);
        }
        return StatusCode(201);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserForAuthenticationDto userAuthDto)
    {
        var result = await _service.AuthenticationService.ValidateUserAsync(userAuthDto);
        if(!result)
            return Unauthorized();
        var tokenDto = await _service.AuthenticationService.CreateTokenAsync(populateExp:true);
        return Ok(tokenDto);            
    }
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] TokenDto tokenDto)
    {
        if (tokenDto is null)
            return BadRequest("Invaild Client request");
        var newToken = await _service.AuthenticationService.RefreshTokenAsync(tokenDto);
        if (tokenDto is null)
            return Unauthorized();
        return Ok(newToken);
    }
}