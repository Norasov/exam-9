using System.Security.Claims;
using System.Text;
using Application.DTOs;
using Application.Interfaces.Services;
using Application.Response;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class AuthService(
    UserManager<AppUser> userManager,
    IConfiguration configuration) : IAuthService
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly IConfiguration _configuration = configuration;

    public async Task<GenericResponse<bool>> RegisterAsync(RegisterDto dto)
    {
        var email = await _userManager.FindByEmailAsync(dto.Email);
        if (email is not null)
            return GenericResponse<bool>.Fail("Пользователь с таким email уже существует.", 409);

        var user = new AppUser
        {
            UserName = dto.Email.Trim(),
            Email = dto.Email.Trim()
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(" ", result.Errors.Select(e => e.Description));
            return GenericResponse<bool>.Fail(errors, 400);
        }

        return GenericResponse<bool>.Ok(true, "Регистрация прошла успешно.", 201);
    }

    public async Task<GenericResponse<string>> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return GenericResponse<string>.Fail("Неверный email или пароль.", 401);

        var token = await GenerateTokenAsync(user);
        return GenericResponse<string>.Ok(token, "Вход выполнен.");
    }

    private async Task<string> GenerateTokenAsync(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!)
        };

        var userRoles = await _userManager.GetRolesAsync(user);
        foreach (var role in userRoles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpireMinutes"]!)),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}