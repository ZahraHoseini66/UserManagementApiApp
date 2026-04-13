using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using UserManagementApi.Models.Entities;

namespace UserManagementApi.Services;

public class TokenService
{
    private readonly IConfiguration _configuration;
	public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public string CreateToken(UserModel user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name,user.UserName),
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };
        var keyString = _configuration["Jwt:Key"];
        if (string.IsNullOrEmpty(keyString))
            throw new InvalidOperationException("JWT key configuration is missing.");
        var keyBytes = Encoding.UTF8.GetBytes(keyString);
		var key = new SymmetricSecurityKey(keyBytes);
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expire = DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpireMinutes"]??"60"));
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expire,
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
	}
    /// <summary>
    /// Generates a cryptographically random refresh token string.
    /// </summary>
    public RefreshToken CreateRefreshToken(int userId)
    {
        var refreshDays = int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "7");

        return new RefreshToken
        {
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            UserId = userId,
            ExpireAt = DateTime.UtcNow.AddDays(refreshDays),
            IsRevoked = false,
            CreateAt =DateTime.UtcNow

        };
    }
    public ResetPasswordToken CreateResetPasswordToken(int userId)
    {
        var resetHour = int.Parse(_configuration["Jwt:ResetPasswordTokenExpireHours"] ?? "1");
        return new ResetPasswordToken
        {
             Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
             UserId = userId,
             ExpireAt = DateTime.UtcNow.AddHours(resetHour),
             IsRevoked = false,
             CreateAt = DateTime.UtcNow
        };
        
    }
}
