﻿using AutoMapper;
using Library.Entities;
using Library.Entities.DTO;
using Library.Services.Abstracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
namespace Library.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IMapper _mapper;
    private readonly UserManager<User> _user;
    private readonly IConfiguration _configuration;
    private User? _userField;
    public AuthenticationService(IMapper mapper, UserManager<User> user, IConfiguration configuration)
    {
        _mapper = mapper;
        _user = user;
        _configuration = configuration;
    }
    public async Task<IdentityResult> SRegisterUserAsync(UserRegisterDto userRegisterDto)
    {
        var user = _mapper.Map<User>(userRegisterDto);
        var result = await _user.CreateAsync(user, userRegisterDto.Password);
        if (result.Succeeded && userRegisterDto.Roles != null && userRegisterDto.Roles.Any())
            await _user.AddToRolesAsync(user, userRegisterDto.Roles);
        return result;
    }
    public async Task<bool> ValidateUserAsync(UserForAuthenticationDto userValidate)
    {
        _userField = await _user.FindByNameAsync(userValidate.Username);
        var result = (_userField != null && await _user.CheckPasswordAsync(_userField, userValidate.Password));
        if (!result)
        {
            return false; // buraya log gelecek
        }
        return result;
    }
    public async Task<TokenDto> CreateTokenAsync(bool populateExp)
    {
        var signinCredentials = GetSignInCredentials();
        var claims = await GetClaimsAsync();
        var tokenOptions = GenerateTokenOptions(signinCredentials, claims);
        var refreshToken = GenerateRefreshToken();
        _userField.RefreshToken = refreshToken;
        if (populateExp)
            _userField.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
        await _user.UpdateAsync(_userField);
        var accessToken = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        return new TokenDto { AccessToken = accessToken, RefreshToken = refreshToken };
    }
    public async Task<TokenDto> RefreshTokenAsync(TokenDto tokenDto)
    {
         var principal = GetPrincipalFromExpiredToken(tokenDto.AccessToken);
            var user = await _user.FindByNameAsync(principal.Identity.Name);
            if (user == null || user.RefreshToken != tokenDto.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
                throw new ArgumentException("Invalid refresh token");
            _userField = user;
            return await CreateTokenAsync(populateExp: false);
    }
    private SigningCredentials GetSignInCredentials()
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var key = Encoding.UTF8.GetBytes(jwtSettings.GetSection("secretKey").Value);
        var secret = new SymmetricSecurityKey(key);
        return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
    }
    private async Task<List<Claim>> GetClaimsAsync()
    {
        var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, _userField.UserName),
                    new Claim(ClaimTypes.NameIdentifier, _userField.Id) // Kullanıcı ID'sini token'a ekliyoruz
                };
        var roles = await _user.GetRolesAsync(_userField);
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }
        return claims;
    }
    private JwtSecurityToken GenerateTokenOptions(SigningCredentials signinCredentials, List<Claim> claims)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var tokenOptions = new JwtSecurityToken(
            issuer: jwtSettings.GetSection("validIssuer").Value,
            audience: jwtSettings.GetSection("validAudience").Value,
            claims: claims,
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings.GetSection("expires").Value)),
            signingCredentials: signinCredentials);
        return tokenOptions;
    }
    // refresh token oluşturma
    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
    // refresh token doğrulama
    private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["secretKey"];
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true, // 
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.GetSection("secretKey").Value)),
            ValidIssuer = jwtSettings["validIssuer"],
            ValidAudience = jwtSettings["validAudience"]
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        SecurityToken securityToken;
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out securityToken);
        var jwtSecurityToken = securityToken as JwtSecurityToken;
        if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            throw new SecurityTokenException("Invalid token");
        return principal;
    }
}
