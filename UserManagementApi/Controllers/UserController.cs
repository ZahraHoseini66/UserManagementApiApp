using System.Linq.Expressions;
using System.Security.Claims;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Data;
using UserManagementApi.Models.Entities;
using UserManagementApi.Services;

namespace UserManagementApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    ApplicationDbContext _db;
    private readonly TokenService _tokenService;
    private readonly EmailService _emailService;
    private readonly UserService _userService;
    public UserController(ApplicationDbContext db, TokenService tokenService , EmailService emailService)
    {
        _db = db;
        _tokenService = tokenService;
        _emailService = emailService;
        _userService = new UserService();


    }
    [HttpPost("register")]
    public void RegisterUser(string username, string password, string email, int role)
    {
        UserModel user = new();
        user.UserName = username;
        user.Password = _userService.HashePassword(user, password);
        user.CreateAt = DateTime.Now;
        user.Role = role;
        user.Email = email;
        _db.users.Add(user);
        _db.SaveChanges();
    }
    [HttpPost("login")]
    public ActionResult Login(string username, string password)
    {
        var user = _db.users.Where(user => user.UserName == username).FirstOrDefault();
        if (user == null) return Unauthorized();
        {
            var hasher = new PasswordHasher<UserModel>();
            if (hasher.VerifyHashedPassword(user, user.Password, password) == PasswordVerificationResult.Success)
            {
                var accessToken = _tokenService.CreateToken(user);
                var refreshToken = _tokenService.CreateRefreshToken(user.UserId);
                _db.SaveChanges();
                return Ok(new { 
                  accessToken,
                refreshToken = refreshToken.Token});

            }
            return Unauthorized();
        }
    }

    /// <summary>
    /// Accepts a refresh token and returns a new access + refresh token pair.
    /// </summary>
    [HttpPost("refresh")]
    public ActionResult Refresh(string refreshToken)
    {
        var storedToken = _db.RefreshTokens.FirstOrDefault(t => t.Token == refreshToken && !t.IsRevoked);
        if(storedToken == null)
            return Unauthorized();
        var user = _db.users.FirstOrDefault(u => u.UserId == storedToken.UserId);
        if(user==null)
            return Unauthorized();
        storedToken.IsRevoked = true;
       var newAccessToken = _tokenService.CreateToken(user);
       var newRefreshToken = _tokenService.CreateRefreshToken(user.UserId); 
       _db.RefreshTokens.Add(newRefreshToken);
        _db.SaveChanges();
        return Ok(new

        {
            accessToken = newAccessToken,
            refreshToken = newRefreshToken
        });


    }
    [HttpPost("logout")]
    [Authorize]
    public ActionResult Logout(string refreshToken)
    { 
        var storedToken = _db.RefreshTokens.FirstOrDefault(t=>t.Token == refreshToken && !t.IsRevoked);
        if (storedToken is null)
            return NotFound();
        storedToken.IsRevoked = true;
        _db.SaveChanges();
        return Ok();
    }
    

    [HttpGet("users")]
    [Authorize(Roles = "1")]
    public List<UserModel> Users()
    {
        return _db.users.ToList();
    }
    [HttpGet("GetUserDetails")]
    [Authorize]
    public ActionResult<UserModel> GetUserDetails(int userId)
    {
        var isAdmin = User.IsInRole("1");
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isSelf = int.TryParse(currentUserId, out var parsedId) && parsedId == userId;

        if (!isAdmin && !isSelf)
            return Forbid();

        var user = _db.users.FirstOrDefault(u => u.UserId == userId);
        if (user is null)
            return NotFound();

        return Ok(user);
    }
    [HttpPost("ForgotPassword")]
    public ActionResult ForgotPassword(string userName)
    {
        var user = _db.users.FirstOrDefault(u => u.UserName == userName);
        if (user is null) return NotFound();
        ResetPasswordToken resetPasswordToken = _tokenService.CreateResetPasswordToken(user.UserId);
        _db.ResetPasswordTokens.Add(resetPasswordToken);
        _db.SaveChanges();
        _emailService.SendResetPasswordEmail(user.Email, resetPasswordToken);
        return Ok(new
        {
          resetToken =  resetPasswordToken
        });
    }
    [HttpPost("ResetPassword")]
	//public ActionResult ResetPassword(string resetToken, string username , string newPassword)
	public ActionResult ResetPassword([FromBody] Models.DTOs.ResetPasswordRequest request)

	{
        var user = _db.users.FirstOrDefault(u => u.UserName == request.Username);
            if(user is null) return NotFound();
       var resetPasswordToken = _db.ResetPasswordTokens.FirstOrDefault(
                                                                     rt => rt.Token == request.ResetToken
                                                                     &&
                                                                     rt.UserId == user.UserId
                                                                     &&
                                                                     !rt.IsRevoked
                                                                     &&
                                                                     rt.ExpireAt >= DateTime.UtcNow
                                                                     );
        if (resetPasswordToken is null) return Unauthorized();
        user.Password = _userService.HashePassword(user,request.NewPassword);

        resetPasswordToken.IsRevoked = true;

        _db.SaveChanges();

        return Ok();
        

    }

    [HttpPost("DeleteUser")]
    public ActionResult DeleteUser(int userId)
    {
      var user = _db.users.FirstOrDefault(u => u.UserId == userId);
        if (user is null) return NotFound();
      user.IsDeleted = true;
        _db.SaveChanges();
        return Ok();
    }






}